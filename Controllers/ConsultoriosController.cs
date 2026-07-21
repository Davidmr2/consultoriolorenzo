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
	public class ConsultoriosController : ControllerBase
	{
		private readonly AppDbContext _context;

		public ConsultoriosController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<Consultorio>>> GetConsultorios()
		{
			return await _context.Consultorios.ToListAsync();
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<Consultorio>> GetConsultorio(int id)
		{
			var consultorio = await _context.Consultorios.FindAsync(id);

			if (consultorio == null)
				return NotFound();

			return consultorio;
		}

		[HttpPost]
		public async Task<ActionResult<Consultorio>> PostConsultorio(Consultorio consultorio)
		{
			_context.Consultorios.Add(consultorio);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetConsultorio), new { id = consultorio.Id }, consultorio);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> PutConsultorio(int id, Consultorio consultorio)
		{
			if (id != consultorio.Id)
				return BadRequest();

			_context.Entry(consultorio).State = EntityState.Modified;

			try
			{
				await _context.SaveChangesAsync();
			}
			catch
			{
				if (!_context.Consultorios.Any(x => x.Id == id))
					return NotFound();

				throw;
			}

			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteConsultorio(int id)
		{
			var consultorio = await _context.Consultorios.FindAsync(id);

			if (consultorio == null)
				return NotFound();

			_context.Consultorios.Remove(consultorio);

			await _context.SaveChangesAsync();

			return NoContent();
		}
	}
}