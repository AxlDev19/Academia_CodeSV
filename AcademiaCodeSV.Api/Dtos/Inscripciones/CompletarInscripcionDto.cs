using System.ComponentModel.DataAnnotations;

namespace AcademiaCodeSV.Api.Dtos.Inscripciones;

public record CompletarInscripcionDto(
    [Required, Range(0, 10)]
    decimal? Nota
);