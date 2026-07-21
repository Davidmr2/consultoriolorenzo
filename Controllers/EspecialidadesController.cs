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
	public class EspecialidadesController : ControllerBase
	{
		private readonly AppDbContext _context;

		public EspecialidadesController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<Especialidad>>> GetEspecialidades()
		{
			return await _context.Especialidades.ToListAsync();
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<Especialidad>> GetEspecialidad(int id)
		{
			var especialidad = await _context.Especialidades.FindAsync(id);

			if (especialidad == null)
				return NotFound();

			return especialidad;
		}

		[HttpPost]
		public async Task<ActionResult<Especialidad>> PostEspecialidad(Especialidad especialidad)
		{
			_context.Especialidades.Add(especialidad);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetEspecialidad), new { id = especialidad.Id }, especialidad);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> PutEspecialidad(int id, Especialidad especialidad)
		{
			if (id != especialidad.Id)
				return BadRequest();

			_context.Entry(especialidad).State = EntityState.Modified;

			try
			{
				await _context.SaveChangesAsync();
			}
			catch
			{
				if (!_context.Especialidades.Any(x => x.Id == id))
					return NotFound();

				throw;
			}

			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteEspecialidad(int id)
		{
			var especialidad = await _context.Especialidades.FindAsync(id);

			if (especialidad == null)
				return NotFound();

			_context.Especialidades.Remove(especialidad);

			await _context.SaveChangesAsync();

			return NoContent();
		}
	}
}