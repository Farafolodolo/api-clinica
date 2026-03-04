using Microsoft.EntityFrameworkCore;
using ApiClinica.Models;

namespace ApiClinica.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<AntecedenteMedico> AntecedentesMedicos => Set<AntecedenteMedico>();
    public DbSet<Cita> Citas => Set<Cita>();
    public DbSet<Consulta> Consultas => Set<Consulta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relación 1:1 Paciente – Antecedente
        modelBuilder.Entity<AntecedenteMedico>()
            .HasOne(a => a.Paciente)
            .WithOne(p => p.AntecedenteMedico)
            .HasForeignKey<AntecedenteMedico>(a => a.IdPaciente);

        // Relación 1:N Paciente – Citas
        modelBuilder.Entity<Cita>()
            .HasOne(c => c.Paciente)
            .WithMany(p => p.Citas)
            .HasForeignKey(c => c.IdPaciente);

        // Relación 1:1 Cita – Consulta
        modelBuilder.Entity<Consulta>()
            .HasOne(c => c.Cita)
            .WithOne(ci => ci.Consulta)
            .HasForeignKey<Consulta>(c => c.IdCita);

        // Relación 1:N Paciente – Consultas
        modelBuilder.Entity<Consulta>()
            .HasOne(c => c.Paciente)
            .WithMany(p => p.Consultas)
            .HasForeignKey(c => c.IdPaciente);

        // User – Role
        modelBuilder.Entity<User>()
            .HasOne(u => u.RoleNav)
            .WithMany()
            .HasForeignKey(u => u.Role);
    }
}
