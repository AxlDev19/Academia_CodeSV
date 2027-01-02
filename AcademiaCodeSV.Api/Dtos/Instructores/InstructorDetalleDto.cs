using AcademiaCodeSV.Api.Dtos.Cursos;

namespace AcademiaCodeSV.Api.Dtos.Instructores;

public record InstructorDetalleDto(    
    int Id,
    string Nombre,    
    string Email,
    List<CursoResumenDto> Cursos
);