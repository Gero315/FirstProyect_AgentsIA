using Tickets.Api.Domain;

namespace Tickets.Api.Dtos;

public sealed record TicketResponse(
    int Id,
    string Title,
    string Description,
    TicketStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public static TicketResponse FromEntity(Ticket ticket) => new(
        ticket.Id,
        ticket.Title,
        ticket.Description,
        ticket.Status,
        ticket.CreatedAt,
        ticket.UpdatedAt);
}
