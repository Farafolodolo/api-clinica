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
public class CitasController : ControllerBase
{
    private readonly AppDbContext _db;

    public CitasController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/citas?fecha=2026-03-04  (citas de un día)
    // GET api/citas?desde=2026-03-01&hasta=2026-03-07  (rango)
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] DateOnly? fecha,
        [FromQuery] DateOnly? desde,
        [FromQuery] DateOnly? hasta)
    {
        var query = _db.Citas
            .Include(c => c.Paciente)
            .AsQueryable();

        if (fecha.HasValue)
        {
            var start = fecha.Value.ToDateTime(TimeOnly.MinValue);
            var end = fecha.Value.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(c => c.FechaHoraCita >= start && c.FechaHoraCita <= end);
        }
        else if (desde.HasValue && hasta.HasValue)
        {
            var start = desde.Value.ToDateTime(TimeOnly.MinValue);
            var end = hasta.Value.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(c => c.FechaHoraCita >= start && c.FechaHoraCita <= end);
        }

        var citas = await query
            .OrderBy(c => c.FechaHoraCita)
            .ToListAsync();

        return Ok(citas);
    }

    // GET api/citas/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var cita = await _db.Citas
            .Include(c => c.Paciente)
            .Include(c => c.Consulta)
            .FirstOrDefaultAsync(c => c.IdCita == id);

        if (cita == null) return NotFound();
        return Ok(cita);
    }

    // GET api/citas/paciente/5
    [HttpGet("paciente/{idPaciente}")]
    public async Task<IActionResult> GetByPaciente(int idPaciente)
    {
        var citas = await _db.Citas
            .Where(c => c.IdPaciente == idPaciente)
            .OrderByDescending(c => c.FechaHoraCita)
            .ToListAsync();

        return Ok(citas);
    }

    // POST api/citas
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CitaCreateDto dto)
    {
        if (dto.FechaHoraCita <= DateTime.Now)
            return BadRequest(new { message = "La fecha y hora de la cita debe ser posterior al momento actual." });

        var cita = new Cita
        {
            IdPaciente = dto.IdPaciente,
            FechaHoraCita = dto.FechaHoraCita,
            DuracionMinutos = dto.DuracionMinutos,
            MotivoBreve = dto.MotivoBreve
        };

        _db.Citas.Add(cita);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = cita.IdCita }, cita);
    }

    // PUT api/citas/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CitaUpdateDto dto)
    {
        var cita = await _db.Citas.FindAsync(id);
        if (cita == null) return NotFound();

        if (dto.FechaHoraCita.HasValue)
        {
            if (dto.FechaHoraCita.Value <= DateTime.Now)
                return BadRequest(new { message = "La fecha y hora de la cita debe ser posterior al momento actual." });
            cita.FechaHoraCita = dto.FechaHoraCita.Value;
        }
        if (dto.DuracionMinutos.HasValue) cita.DuracionMinutos = dto.DuracionMinutos.Value;
        if (dto.Estatus != null) cita.Estatus = dto.Estatus;
        if (dto.MotivoBreve != null) cita.MotivoBreve = dto.MotivoBreve;

        await _db.SaveChangesAsync();
        return Ok(cita);
    }

    // DELETE api/citas/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cita = await _db.Citas.FindAsync(id);
        if (cita == null) return NotFound();

        _db.Citas.Remove(cita);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
