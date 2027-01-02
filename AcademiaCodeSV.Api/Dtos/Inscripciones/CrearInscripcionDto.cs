using System.ComponentModel.DataAnnotations;

namespace AcademiaCodeSV.Api.Dtos.Inscripciones;

public record CrearInscripcionDto(
    [Required]
    int EstudianteId,
    [Required]
    int CursoId
);