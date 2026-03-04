using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiClinica.Models;

[Table("tbl_users")]
public class User
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("nickname")]
    public string Nickname { get; set; } = string.Empty;

    [Required]
    [Column("password")]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Column("firstname")]
    public string Firstname { get; set; } = string.Empty;

    [Required]
    [Column("lastname")]
    public string Lastname { get; set; } = string.Empty;

    [Column("role")]
    public int Role { get; set; }

    [Column("usercreate")]
    public int UserCreate { get; set; }

    [Column("usermod")]
    public int? UserMod { get; set; }

    [Column("creation_date")]
    public DateTime CreationDate { get; set; } = DateTime.UtcNow;

    [Column("modification_date")]
    public DateTime ModificationDate { get; set; } = DateTime.UtcNow;

    [Column("active")]
    public bool Active { get; set; } = true;

    // Navigation
    [ForeignKey("Role")]
    public Role? RoleNav { get; set; }
}
