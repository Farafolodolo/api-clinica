using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiClinica.Models;

[Table("antecedentesmedicos")]
public class AntecedenteMedico
{
    [Key]
    [Column("idantecedente")]
    public int IdAntecedente { get; set; }

    [Column("idpaciente")]
    public int IdPaciente { get; set; }

    [Column("alergias")]
    public string? Alergias { get; set; }

    [Column("cirugiasprevias")]
    public string? CirugiasPrevias { get; set; }

    [Column("enfermedadescronicas")]
    public string? EnfermedadesCronicas { get; set; }

    [Column("antecedentesfamiliares")]
    public string? AntecedentesFamiliares { get; set; }

    // Navigation
    [ForeignKey("IdPaciente")]
    public Paciente? Paciente { get; set; }
}
