using System.ComponentModel.DataAnnotations;

namespace Consultoriolorenzo.Models
{
	public class Especialidad
	{
		[Key]
		public int Id { get; set; }

		[Required(ErrorMessage = "El nombre de la especialidad es obligatorio")]
		[StringLength(100)]
		public string Nombre { get; set; } = string.Empty;

		[StringLength(250)]
		public string? Descripcion { get; set; }

		// Relación: Una especialidad puede tener muchos dentistas
		public ICollection<Dentista>? Dentistas { get; set; }
	}
}
