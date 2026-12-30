using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tickets.Api.Data;
using Tickets.Api.Domain;
using Tickets.Api.Dtos;

namespace Tickets.Api.Controllers;

[ApiController]
[Route("api/tickets")]
public sealed class TicketsController(TicketsDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TicketResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TicketResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var tickets = await dbContext.Tickets
            .AsNoTracking()
            .OrderByDescending(ticket => ticket.CreatedAt)
            .ThenByDescending(ticket => ticket.Id)
            .Select(ticket => new TicketResponse(
                ticket.Id,
                ticket.Title,
                ticket.Description,
                ticket.Status,
                ticket.CreatedAt,
                ticket.UpdatedAt))
            .ToListAsync(cancellationToken);

        return Ok(tickets);
    }

    [HttpPost]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TicketResponse>> Create(
        CreateTicketRequest request,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var ticket = new Ticket
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Status = TicketStatus.New,
            CreatedAt = now,
            UpdatedAt = now
        };

        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync(cancellationToken);

        var response = TicketResponse.FromEntity(ticket);
        return Created($"/api/tickets/{ticket.Id}", response);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketResponse>> UpdateStatus(
        int id,
        UpdateTicketStatusRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await dbContext.Tickets.FindAsync([id], cancellationToken);
        if (ticket is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Ticket no encontrado",
                detail: $"No existe un ticket con id {id}.");
        }

        ticket.Status = request.Status!.Value;
        ticket.UpdatedAt = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(TicketResponse.FromEntity(ticket));
    }
}
