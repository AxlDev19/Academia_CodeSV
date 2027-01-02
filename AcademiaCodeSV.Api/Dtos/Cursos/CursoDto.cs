using AcademiaCodeSV.Api.Enums;

namespace AcademiaCodeSV.Api.Dtos.Cursos;

public record CursoDto(
    int Id,
    string Nombre,
    Nivel Nivel,
    int CupoMaximo,
    int InscritosActivos,
    int InstructorId,
    string NombreInstructor
);