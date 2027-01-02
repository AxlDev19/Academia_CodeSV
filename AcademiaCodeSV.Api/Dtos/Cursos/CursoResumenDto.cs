using AcademiaCodeSV.Api.Enums;

namespace AcademiaCodeSV.Api.Dtos.Cursos;

public record CursoResumenDto(
    int Id,
    string Titulo,
    Nivel Nivel
);