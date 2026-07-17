using System.ComponentModel.DataAnnotations;

namespace Consultoriolorenzo.Models
{
	public class Motivo
	{
		[Key]
		public int Id { get; set; }

		[Required(ErrorMessage = "El motivo es obligatorio")]
		[StringLength(150)]
		public string Nombre { get; set; } = string.Empty;

		[StringLength(300)]
		public string? Descripcion { get; set; }

		// Un motivo puede estar en muchas citas
		public ICollection<Cita>? Citas { get; set; }
	}
}