using System.ComponentModel.DataAnnotations;

namespace Tickets.Api.Dtos;

public sealed class CreateTicketRequest
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(120, ErrorMessage = "El título no puede superar los 120 caracteres.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(2000, ErrorMessage = "La descripción no puede superar los 2000 caracteres.")]
    public string Description { get; set; } = string.Empty;
}
