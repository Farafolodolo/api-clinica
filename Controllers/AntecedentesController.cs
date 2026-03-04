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
public class AntecedentesController : ControllerBase
{
    private readonly AppDbContext _db;

    public AntecedentesController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/antecedentes/paciente/5
    [HttpGet("paciente/{idPaciente}")]
    public async Task<IActionResult> GetByPaciente(int idPaciente)
    {
        var antecedente = await _db.AntecedentesMedicos
            .FirstOrDefaultAsync(a => a.IdPaciente == idPaciente);

        if (antecedente == null) return NotFound();
        return Ok(antecedente);
    }

    // POST api/antecedentes
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AntecedenteCreateDto dto)
    {
        // Verificar que no exista ya
        if (await _db.AntecedentesMedicos.AnyAsync(a => a.IdPaciente == dto.IdPaciente))
            return BadRequest(new { message = "El paciente ya tiene antecedentes registrados." });

        var antecedente = new AntecedenteMedico
        {
            IdPaciente = dto.IdPaciente,
            Alergias = dto.Alergias,
            CirugiasPrevias = dto.CirugiasPrevias,
            EnfermedadesCronicas = dto.EnfermedadesCronicas,
            AntecedentesFamiliares = dto.AntecedentesFamiliares
        };

        _db.AntecedentesMedicos.Add(antecedente);
        await _db.SaveChangesAsync();
        return Created($"/api/antecedentes/paciente/{dto.IdPaciente}", antecedente);
    }

    // PUT api/antecedentes/paciente/5
    [HttpPut("paciente/{idPaciente}")]
    public async Task<IActionResult> Update(int idPaciente, [FromBody] AntecedenteUpdateDto dto)
    {
        var antecedente = await _db.AntecedentesMedicos
            .FirstOrDefaultAsync(a => a.IdPaciente == idPaciente);

        if (antecedente == null) return NotFound();

        if (dto.Alergias != null) antecedente.Alergias = dto.Alergias;
        if (dto.CirugiasPrevias != null) antecedente.CirugiasPrevias = dto.CirugiasPrevias;
        if (dto.EnfermedadesCronicas != null) antecedente.EnfermedadesCronicas = dto.EnfermedadesCronicas;
        if (dto.AntecedentesFamiliares != null) antecedente.AntecedentesFamiliares = dto.AntecedentesFamiliares;

        await _db.SaveChangesAsync();
        return Ok(antecedente);
    }
}
