using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiClinica.Models;

[Table("pacientes")]
public class Paciente
{
    [Key]
    [Column("idpaciente")]
    public int IdPaciente { get; set; }

    [Required]
    [Column("nombrecompleto")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required]
    [Column("fechanacimiento")]
    public DateOnly FechaNacimiento { get; set; }

    [Column("sexo")]
    public string? Sexo { get; set; }

    [Column("direccion")]
    public string? Direccion { get; set; }

    [Column("telefono")]
    public string? Telefono { get; set; }

    [Column("contactoemergencia_nombre")]
    public string? ContactoEmergenciaNombre { get; set; }

    [Column("contactoemergencia_telefono")]
    public string? ContactoEmergenciaTelefono { get; set; }

    [Column("fecharegistro")]
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    // Navigation
    public AntecedenteMedico? AntecedenteMedico { get; set; }
    public ICollection<Cita>? Citas { get; set; }
    public ICollection<Consulta>? Consultas { get; set; }
}
