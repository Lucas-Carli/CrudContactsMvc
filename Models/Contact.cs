using System.ComponentModel.DataAnnotations;
namespace CrudContactMVC.Models;

public class Contact
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es requerido")]
    [MaxLength(200, ErrorMessage = "El nombre no puede exceder los 200 caracteres")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "El teléfono es requerido")]
    [MaxLength(20, ErrorMessage = "El teléfono no puede exceder los 20 caracteres")]
    [Phone(ErrorMessage = "El teléfono no es válido")]
    public string Phone { get; set; } = null!;

    [Required(ErrorMessage = "El email es requerido")]
    [MaxLength(100, ErrorMessage = "El email no puede exceder los 100 caracteres")]
    [EmailAddress(ErrorMessage = "El email no es válido")]
    public string Email { get; set; } = null!;

    [MaxLength(200, ErrorMessage = "La dirección no puede exceder los 200 caracteres")]
    public string? Address { get; set; }
}