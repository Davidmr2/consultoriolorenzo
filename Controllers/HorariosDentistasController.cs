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
	public class HorariosDentistasController : ControllerBase
	{
		private readonly AppDbContext _context;

		public HorariosDentistasController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<HorarioDentista>>> GetHorarios()
		{
			return await _context.HorariosDentistas
				.Include(h => h.Dentista)
				.ToListAsync();
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<HorarioDentista>> GetHorario(int id)
		{
			var horario = await _context.HorariosDentistas
				.Include(h => h.Dentista)
				.FirstOrDefaultAsync(h => h.Id == id);

			if (horario == null)
				return NotFound();

			return horario;
		}

		[HttpPost]
		public async Task<ActionResult<HorarioDentista>> PostHorario(HorarioDentista horario)
		{
			_context.HorariosDentistas.Add(horario);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetHorario), new { id = horario.Id }, horario);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> PutHorario(int id, HorarioDentista horario)
		{
			if (id != horario.Id)
				return BadRequest();

			_context.Entry(horario).State = EntityState.Modified;

			try
			{
				await _context.SaveChangesAsync();
			}
			catch
			{
				if (!_context.HorariosDentistas.Any(x => x.Id == id))
					return NotFound();

				throw;
			}

			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteHorario(int id)
		{
			var horario = await _context.HorariosDentistas.FindAsync(id);

			if (horario == null)
				return NotFound();

			_context.HorariosDentistas.Remove(horario);

			await _context.SaveChangesAsync();

			return NoContent();
		}
	}
}