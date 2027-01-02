using System.ComponentModel.DataAnnotations;

namespace AcademiaCodeSV.Api.Dtos.Inscripciones;

public record CrearInscripcionDto(
    int EstudianteId,
    int CursoId
);