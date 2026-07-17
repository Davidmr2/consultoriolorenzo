using System.ComponentModel.DataAnnotations;

namespace Consultoriolorenzo.Models
{
	public class Consultorio
	{
		[Key]
		public int Id { get; set; }

		[Required(ErrorMessage = "El nombre del consultorio es obligatorio")]
		[StringLength(100)]
		public string Nombre { get; set; } = string.Empty;

		[Required(ErrorMessage = "La ubicación es obligatoria")]
		[StringLength(150)]
		public string Ubicacion { get; set; } = string.Empty;

		[StringLength(250)]
		public string? Descripcion { get; set; }

		// Un consultorio puede tener muchas citas
		public ICollection<Cita>? Citas { get; set; }
	}
}