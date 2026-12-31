using AcademiaCodeSV.Api.Enums;

namespace AcademiaCodeSV.Api.Models;

public class Curso
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public Nivel Nivel { get; set; }
    public int CupoMaximo { get; set; }
    public int InstructorId { get; set; }
}