using System.ComponentModel.DataAnnotations;

namespace ToDoList_WindowsForms.Models;

public class Tarea
{
    public int Id { get; set; }

    [Required]
    [MaxLength(250)]
    public string Descripcion { get; set; } = string.Empty;

    [Required]
    public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;

    [Required]
    public DateTime FechaLimite { get; set; } = DateTime.Today;

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
