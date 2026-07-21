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
	public class MotivosController : ControllerBase
	{
		private readonly AppDbContext _context;

		public MotivosController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<Motivo>>> GetMotivos()
		{
			return await _context.Motivos.ToListAsync();
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<Motivo>> GetMotivo(int id)
		{
			var motivo = await _context.Motivos.FindAsync(id);

			if (motivo == null)
				return NotFound();

			return motivo;
		}

		[HttpPost]
		public async Task<ActionResult<Motivo>> PostMotivo(Motivo motivo)
		{
			_context.Motivos.Add(motivo);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetMotivo), new { id = motivo.Id }, motivo);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> PutMotivo(int id, Motivo motivo)
		{
			if (id != motivo.Id)
				return BadRequest();

			_context.Entry(motivo).State = EntityState.Modified;

			try
			{
				await _context.SaveChangesAsync();
			}
			catch
			{
				if (!_context.Motivos.Any(x => x.Id == id))
					return NotFound();

				throw;
			}

			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteMotivo(int id)
		{
			var motivo = await _context.Motivos.FindAsync(id);

			if (motivo == null)
				return NotFound();

			_context.Motivos.Remove(motivo);

			await _context.SaveChangesAsync();

			return NoContent();
		}
	}
}