using Consultoriolorenzo.Data;
using Consultoriolorenzo.DTOs;
using Consultoriolorenzo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Consultoriolorenzo.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class CitasController : ControllerBase
	{
		private readonly AppDbContext _context;

		public CitasController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<Cita>>> GetCitas()
		{
			return await _context.Citas
				.Include(c => c.Paciente)
				.Include(c => c.Dentista)
					.ThenInclude(d => d.Especialidad)
				.Include(c => c.Servicio)
				.Include(c => c.Motivo)
				.Include(c => c.Consultorio)
				.ToListAsync();
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<Cita>> GetCita(int id)
		{
			var cita = await _context.Citas
				.Include(c => c.Paciente)
				.Include(c => c.Dentista)
					.ThenInclude(d => d.Especialidad)
				.Include(c => c.Servicio)
				.Include(c => c.Motivo)
				.Include(c => c.Consultorio)
				.FirstOrDefaultAsync(c => c.Id == id);

			if (cita == null)
				return NotFound();

			return cita;
		}

		[HttpPost]
		public async Task<ActionResult<Cita>> PostCita(CitaDTO dto)
		{
			bool existe = await _context.Citas.AnyAsync(c =>
				c.DentistaId == dto.DentistaId &&
				c.FechaCita == dto.FechaCita &&
				c.HoraCita == dto.HoraCita);

			if (existe)
				return BadRequest("El dentista ya tiene una cita asignada en esa fecha y hora.");

			var cita = new Cita
			{
				PacienteId = dto.PacienteId,
				DentistaId = dto.DentistaId,
				ServicioId = dto.ServicioId,
				MotivoId = dto.MotivoId,
				ConsultorioId = dto.ConsultorioId,
				FechaCita = dto.FechaCita,
				HoraCita = dto.HoraCita
			};

			_context.Citas.Add(cita);
			await _context.SaveChangesAsync();

			return Ok(cita);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> PutCita(int id, Cita cita)
		{
			if (id != cita.Id)
				return BadRequest();

			_context.Entry(cita).State = EntityState.Modified;

			await _context.SaveChangesAsync();

			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteCita(int id)
		{
			var cita = await _context.Citas.FindAsync(id);

			if (cita == null)
				return NotFound();

			_context.Citas.Remove(cita);

			await _context.SaveChangesAsync();

			return NoContent();
		}
	}
}
