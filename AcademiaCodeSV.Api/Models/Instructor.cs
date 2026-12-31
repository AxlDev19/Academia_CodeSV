using System.ComponentModel.DataAnnotations;

namespace AcademiaCodeSV.Api.Models;

public class Instructor
{
    public int Id { get; set; }

    [MaxLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    public List<Curso> Cursos { get; set; } = new();
}