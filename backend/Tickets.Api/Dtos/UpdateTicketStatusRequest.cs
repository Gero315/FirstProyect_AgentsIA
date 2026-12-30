using System.ComponentModel.DataAnnotations;
using Tickets.Api.Domain;

namespace Tickets.Api.Dtos;

public sealed class UpdateTicketStatusRequest
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [EnumDataType(typeof(TicketStatus), ErrorMessage = "El estado no es válido.")]
    public TicketStatus? Status { get; set; }
}
