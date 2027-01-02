using AcademiaCodeSV.Api.Enums;

namespace AcademiaCodeSV.Api.Dtos.Estudiantes;

public record InscripcionDeEstudianteDto(
    int InscripcionId,
    int CursoId,
    string TituloCurso,
    EstadoInscripcion Estado,
    decimal? Nota
);