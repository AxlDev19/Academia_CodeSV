using AcademiaCodeSV.Api.Enums;

namespace AcademiaCodeSV.Api.Dtos.Cursos;

public record EstudianteInscritoDto(
    int InscripcionId,
    int EstudianteId,
    string NombreEstudiante,
    EstadoInscripcion Estado,
    decimal? Nota
);