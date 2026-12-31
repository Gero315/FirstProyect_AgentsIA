using System.ComponentModel.DataAnnotations;

namespace Tickets.Api.Dtos;

public sealed class CreateTicketRequest
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(120, ErrorMessage = "El título no puede superar los 120 caracteres.")]
    [RegularExpression(@"[\s\S]*\p{L}[\s\S]*", ErrorMessage = "El título debe contener al menos una letra.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(2000, ErrorMessage = "La descripción no puede superar los 2000 caracteres.")]
    [RegularExpression(@"[\s\S]*\p{L}[\s\S]*", ErrorMessage = "La descripción debe contener al menos una letra.")]
    public string Description { get; set; } = string.Empty;
}
