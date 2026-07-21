using Consultoriolorenzo.Data;
using Consultoriolorenzo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Consultoriolorenzo.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class PacientesController : ControllerBase
	{
		private readonly AppDbContext _context;

		public PacientesController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<Paciente>>> GetPacientes()
		{
			return await _context.Pacientes.ToListAsync();
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<Paciente>> GetPaciente(int id)
		{
			var paciente = await _context.Pacientes.FindAsync(id);

			if (paciente == null)
				return NotFound();

			return paciente;
		}

		[HttpPost]
		public async Task<ActionResult<Paciente>> PostPaciente(Paciente paciente)
		{
			_context.Pacientes.Add(paciente);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetPaciente), new { id = paciente.Id }, paciente);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> PutPaciente(int id, Paciente paciente)
		{
			if (id != paciente.Id)
				return BadRequest();

			_context.Entry(paciente).State = EntityState.Modified;

			try
			{
				await _context.SaveChangesAsync();
			}
			catch
			{
				if (!_context.Pacientes.Any(x => x.Id == id))
					return NotFound();

				throw;
			}

			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeletePaciente(int id)
		{
			var paciente = await _context.Pacientes.FindAsync(id);

			if (paciente == null)
				return NotFound();

			_context.Pacientes.Remove(paciente);

			await _context.SaveChangesAsync();

			return NoContent();
		}
	}
}
