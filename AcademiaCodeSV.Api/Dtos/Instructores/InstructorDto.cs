using System.ComponentModel.DataAnnotations;

namespace AcademiaCodeSV.Api.Dtos.Instructores;

public record InstructorDto(    
    int Id,
    string Nombre,    
    string Email
);
