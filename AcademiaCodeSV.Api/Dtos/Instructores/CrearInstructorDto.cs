using System.ComponentModel.DataAnnotations;

namespace AcademiaCodeSV.Api.Dtos.Instructores;

public record CrearInstructorDto(
    [Required, MaxLength(80)] 
    string Nombre,
    [Required, MaxLength(150), EmailAddress]
    string Email
);