using System.ComponentModel.DataAnnotations;

namespace ToDoList_WindowsForms.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required]
    [MaxLength(80)]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
}
