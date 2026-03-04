using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiClinica.Models;

[Table("consultas")]
public class Consulta
{
    [Key]
    [Column("idconsulta")]
    public int IdConsulta { get; set; }

    [Column("idcita")]
    public int IdCita { get; set; }

    [Column("idpaciente")]
    public int IdPaciente { get; set; }

    [Column("fechaconsulta")]
    public DateTime FechaConsulta { get; set; } = DateTime.UtcNow;

    [Column("motivoconsulta")]
    public string? MotivoConsulta { get; set; }

    [Column("pesokg")]
    public decimal? PesoKg { get; set; }

    [Column("presionarterial")]
    public string? PresionArterial { get; set; }

    [Column("temperaturac")]
    public decimal? TemperaturaC { get; set; }

    [Column("sintomas")]
    public string? Sintomas { get; set; }

    [Column("diagnostico")]
    public string? Diagnostico { get; set; }

    // Navigation
    [ForeignKey("IdCita")]
    public Cita? Cita { get; set; }

    [ForeignKey("IdPaciente")]
    public Paciente? Paciente { get; set; }
}
