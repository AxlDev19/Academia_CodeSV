namespace AcademiaCodeSV.Api.Dtos.Estudiantes;

public record EstudianteDetalleDto(
    int Id,
    string Nombre,
    string Email,
    List<InscripcionDeEstudianteDto> Inscripciones
);