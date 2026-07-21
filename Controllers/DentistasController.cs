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
	public class DentistasController : ControllerBase
	{
		private readonly AppDbContext _context;

		public DentistasController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<Dentista>>> GetDentistas()
		{
			return await _context.Dentistas
				.Include(d => d.Especialidad)
				.ToListAsync();
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<Dentista>> GetDentista(int id)
		{
			var dentista = await _context.Dentistas
				.Include(d => d.Especialidad)
				.FirstOrDefaultAsync(d => d.Id == id);

			if (dentista == null)
				return NotFound();

			return dentista;
		}

		[HttpPost]
		public async Task<ActionResult<Dentista>> PostDentista(Dentista dentista)
		{
			_context.Dentistas.Add(dentista);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetDentista), new { id = dentista.Id }, dentista);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> PutDentista(int id, Dentista dentista)
		{
			if (id != dentista.Id)
				return BadRequest();

			_context.Entry(dentista).State = EntityState.Modified;

			try
			{
				await _context.SaveChangesAsync();
			}
			catch
			{
				if (!_context.Dentistas.Any(x => x.Id == id))
					return NotFound();

				throw;
			}

			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteDentista(int id)
		{
			var dentista = await _context.Dentistas.FindAsync(id);

			if (dentista == null)
				return NotFound();

			_context.Dentistas.Remove(dentista);

			await _context.SaveChangesAsync();

			return NoContent();
		}
	}
}