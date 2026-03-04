using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiClinica.Models;

[Table("citas")]
public class Cita
{
    [Key]
    [Column("idcita")]
    public int IdCita { get; set; }

    [Column("idpaciente")]
    public int IdPaciente { get; set; }

    [Required]
    [Column("fechahoracita")]
    public DateTime FechaHoraCita { get; set; }

    [Column("duracionminutos")]
    public int DuracionMinutos { get; set; } = 30;

    [Column("estatus")]
    public string Estatus { get; set; } = "Por confirmar";

    [Column("motivobreve")]
    public string? MotivoBreve { get; set; }

    // Navigation
    [ForeignKey("IdPaciente")]
    public Paciente? Paciente { get; set; }
    public Consulta? Consulta { get; set; }
}
