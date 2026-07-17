using System.ComponentModel.DataAnnotations;

namespace Consultoriolorenzo.Models
{
	public class Servicio
	{
		[Key]
		public int Id { get; set; }

		[Required(ErrorMessage = "El nombre del servicio es obligatorio")]
		[StringLength(100)]
		public string Nombre { get; set; } = string.Empty;

		[StringLength(250)]
		public string? Descripcion { get; set; }

		[Required(ErrorMessage = "El precio es obligatorio")]
		[Range(0.01, 100000)]
		public decimal Precio { get; set; }

		public ICollection<Cita>? Citas { get; set; }
	}
}