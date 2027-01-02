using AcademiaCodeSV.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace AcademiaCodeSV.Api.Dtos.Cursos;

public record CrearCursoDto(
    [Required, MaxLength(100)]
    string Titulo,
    Nivel Nivel,
    [Range(1, 50)]
    int CupoMaximo,
    int InstructorId
);