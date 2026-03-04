using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiClinica.Data;
using ApiClinica.DTOs;
using ApiClinica.Models;
using ApiClinica.Services;

namespace ApiClinica.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConsultasController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly PagosServiceClient _pagosClient;

    public ConsultasController(AppDbContext db, PagosServiceClient pagosClient)
    {
        _db = db;
        _pagosClient = pagosClient;
    }

    // GET api/consultas/paciente/5  — Historial de visitas
    [HttpGet("paciente/{idPaciente}")]
    public async Task<IActionResult> GetByPaciente(int idPaciente)
    {
        var consultas = await _db.Consultas
            .Where(c => c.IdPaciente == idPaciente)
            .OrderByDescending(c => c.FechaConsulta)
            .ToListAsync();

        return Ok(consultas);
    }

    // GET api/consultas/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var consulta = await _db.Consultas
            .Include(c => c.Paciente)
            .Include(c => c.Cita)
            .FirstOrDefaultAsync(c => c.IdConsulta == id);

        if (consulta == null) return NotFound();
        return Ok(consulta);
    }

    // POST api/consultas
    // Al guardar la consulta, se comunica con el microservicio de pagos para crear
    // el registro de pago (Pendiente) y la receta.
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ConsultaCreateDto dto)
    {
        // Verificar que la cita no tenga ya una consulta
        if (await _db.Consultas.AnyAsync(c => c.IdCita == dto.IdCita))
            return BadRequest(new { message = "Esta cita ya tiene una consulta registrada." });

        var consulta = new Consulta
        {
            IdCita = dto.IdCita,
            IdPaciente = dto.IdPaciente,
            MotivoConsulta = dto.MotivoConsulta,
            PesoKg = dto.PesoKg,
            PresionArterial = dto.PresionArterial,
            TemperaturaC = dto.TemperaturaC,
            Sintomas = dto.Sintomas,
            Diagnostico = dto.Diagnostico
        };

        _db.Consultas.Add(consulta);

        // Marcar la cita como "Atendido"
        var cita = await _db.Citas.FindAsync(dto.IdCita);
        if (cita != null)
        {
            cita.Estatus = "Atendido";
        }

        await _db.SaveChangesAsync();

        // ── Comunicación servicio a servicio con Componente 3 ──
        // Se envía al microservicio de Pagos y Recetas para que cree:
        //   1. Un registro de Pago con estatus "Pendiente"
        //   2. Un registro de Receta con la prescripción
        await _pagosClient.CrearPagoYRecetaAsync(
            consulta.IdConsulta,
            dto.MontoPago,
            dto.MetodoPago,
            dto.Prescripcion,
            dto.IndicacionesExtra
        );

        return CreatedAtAction(nameof(GetById), new { id = consulta.IdConsulta }, consulta);
    }

    // PUT api/consultas/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ConsultaUpdateDto dto)
    {
        var consulta = await _db.Consultas.FindAsync(id);
        if (consulta == null) return NotFound();

        if (dto.MotivoConsulta != null) consulta.MotivoConsulta = dto.MotivoConsulta;
        if (dto.PesoKg.HasValue) consulta.PesoKg = dto.PesoKg;
        if (dto.PresionArterial != null) consulta.PresionArterial = dto.PresionArterial;
        if (dto.TemperaturaC.HasValue) consulta.TemperaturaC = dto.TemperaturaC;
        if (dto.Sintomas != null) consulta.Sintomas = dto.Sintomas;
        if (dto.Diagnostico != null) consulta.Diagnostico = dto.Diagnostico;

        await _db.SaveChangesAsync();
        return Ok(consulta);
    }
}
