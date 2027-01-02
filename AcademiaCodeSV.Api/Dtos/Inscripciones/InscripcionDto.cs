using AcademiaCodeSV.Api.Enums;

namespace AcademiaCodeSV.Api.Dtos.Inscripciones;

public record InscripcionDto(
    int Id,
    int EstudianteId,
    string NombreEstudiante,
    int CursoId,
    string TituloCurso,
    DateTime Fecha,
    EstadoInscripcion Estado,
    decimal? Nota
);