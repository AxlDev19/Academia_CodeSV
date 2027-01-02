namespace AcademiaCodeSV.Api.Dtos.Estudiantes;

public record EstudianteDto(
    int Id,
    string Nombre,
    string Email,
    List<InscripcionDeEstudianteDto> Inscripciones
);