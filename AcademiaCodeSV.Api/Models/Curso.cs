using AcademiaCodeSV.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace AcademiaCodeSV.Api.Models;

public class Curso
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Titulo { get; set; } = string.Empty;

    public Nivel Nivel { get; set; }

    public int CupoMaximo { get; set; }

    public int InstructorId { get; set; }

    public Instructor? Instructor { get; set; }

    public List<Inscripcion> Inscripciones { get; set; } = new();
}