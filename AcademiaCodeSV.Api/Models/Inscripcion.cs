using AcademiaCodeSV.Api.Enums;

namespace AcademiaCodeSV.Api.Models;

public class Inscripcion
{
    public int Id { get; set; }
    public int EstudianteId { get; set; }
    public Estudiante? Estudiante { get; set; }
    public int CursoId { get; set; }
    public Curso? Curso { get; set; }
    public DateTime Fecha { get; set; }
    public EstadoInscripcion Estado { get; set; }
    public decimal? Nota { get; set; }
}