using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiClinica.Data;
using ApiClinica.DTOs;
using ApiClinica.Models;

namespace ApiClinica.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PacientesController : ControllerBase
{
    private readonly AppDbContext _db;

    public PacientesController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/pacientes?buscar=texto
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? buscar)
    {
        var query = _db.Pacientes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var term = buscar.ToLower();
            query = query.Where(p =>
                p.NombreCompleto.ToLower().Contains(term) ||
                (p.Telefono != null && p.Telefono.Contains(term))
            );
        }

        var pacientes = await query
            .OrderByDescending(p => p.FechaRegistro)
            .ToListAsync();

        return Ok(pacientes);
    }

    // GET api/pacientes/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var paciente = await _db.Pacientes
            .Include(p => p.AntecedenteMedico)
            .Include(p => p.Citas!.OrderByDescending(c => c.FechaHoraCita))
            .Include(p => p.Consultas!.OrderByDescending(c => c.FechaConsulta))
            .FirstOrDefaultAsync(p => p.IdPaciente == id);

        if (paciente == null) return NotFound();
        return Ok(paciente);
    }

    // POST api/pacientes
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PacienteCreateDto dto)
    {
        // ── Validaciones ──
        if (string.IsNullOrWhiteSpace(dto.NombreCompleto))
            return BadRequest(new { message = "El nombre completo es obligatorio." });

        if (dto.NombreCompleto.Trim().Length < 3)
            return BadRequest(new { message = "El nombre debe tener al menos 3 caracteres." });

        if (dto.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today))
            return BadRequest(new { message = "La fecha de nacimiento no puede ser posterior a hoy." });

        if (!string.IsNullOrEmpty(dto.Telefono) && !System.Text.RegularExpressions.Regex.IsMatch(dto.Telefono, @"^\d{7,15}$"))
            return BadRequest(new { message = "El teléfono debe contener entre 7 y 15 dígitos." });

        var paciente = new Paciente
        {
            NombreCompleto = dto.NombreCompleto.Trim(),
            FechaNacimiento = dto.FechaNacimiento,
            Sexo = dto.Sexo,
            Direccion = dto.Direccion,
            Telefono = dto.Telefono,
            ContactoEmergenciaNombre = dto.ContactoEmergenciaNombre,
            ContactoEmergenciaTelefono = dto.ContactoEmergenciaTelefono
        };

        _db.Pacientes.Add(paciente);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = paciente.IdPaciente }, paciente);
    }

    // PUT api/pacientes/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PacienteUpdateDto dto)
    {
        var paciente = await _db.Pacientes.FindAsync(id);
        if (paciente == null) return NotFound();

        if (dto.NombreCompleto != null)
        {
            if (dto.NombreCompleto.Trim().Length < 3)
                return BadRequest(new { message = "El nombre debe tener al menos 3 caracteres." });
            paciente.NombreCompleto = dto.NombreCompleto.Trim();
        }
        if (dto.FechaNacimiento.HasValue)
        {
            if (dto.FechaNacimiento.Value > DateOnly.FromDateTime(DateTime.Today))
                return BadRequest(new { message = "La fecha de nacimiento no puede ser posterior a hoy." });
            paciente.FechaNacimiento = dto.FechaNacimiento.Value;
        }
        if (dto.Sexo != null) paciente.Sexo = dto.Sexo;
        if (dto.Direccion != null) paciente.Direccion = dto.Direccion;
        if (dto.Telefono != null) paciente.Telefono = dto.Telefono;
        if (dto.ContactoEmergenciaNombre != null) paciente.ContactoEmergenciaNombre = dto.ContactoEmergenciaNombre;
        if (dto.ContactoEmergenciaTelefono != null) paciente.ContactoEmergenciaTelefono = dto.ContactoEmergenciaTelefono;

        await _db.SaveChangesAsync();
        return Ok(paciente);
    }

    // DELETE api/pacientes/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var paciente = await _db.Pacientes.FindAsync(id);
        if (paciente == null) return NotFound();

        _db.Pacientes.Remove(paciente);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
