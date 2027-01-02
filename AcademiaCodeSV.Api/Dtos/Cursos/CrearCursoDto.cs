using AcademiaCodeSV.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace AcademiaCodeSV.Api.Dtos.Cursos;

public record CrearCursoDto(
    [Required, MaxLength(100)]
    string Titulo,
    Nivel Nivel,
    [Required, Range(1, 50)]
    int CupoMaximo,
    [Required]
    int InstructorId
);