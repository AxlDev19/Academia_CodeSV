using AcademiaCodeSV.Api.Dtos.Cursos;
using System.ComponentModel.DataAnnotations;

namespace AcademiaCodeSV.Api.Dtos.Instructores;

public record InstructorDetalleDto(    
    int Id,
    string Nombre,    
    string Email,
    List<CursoResumenDto> Cursos
);