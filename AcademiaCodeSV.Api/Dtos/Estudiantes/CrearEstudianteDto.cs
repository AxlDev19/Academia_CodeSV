using System.ComponentModel.DataAnnotations;

namespace AcademiaCodeSV.Api.Dtos.Estudiantes;

public record CrearEstudianteDto(
    [Required, MaxLength(80)]
    string Nombre,
    [Required, MaxLength(150), EmailAddress]
    string Email
);