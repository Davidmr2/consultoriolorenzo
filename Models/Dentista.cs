using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Consultoriolorenzo.Models
{
	public class Dentista
	{
		[Key]
		public int Id { get; set; }

		[Required(ErrorMessage = "El nombre es obligatorio")]
		[StringLength(100)]
		public string Nombre { get; set; } = string.Empty;

		[Required(ErrorMessage = "El apellido es obligatorio")]
		[StringLength(100)]
		public string Apellido { get; set; } = string.Empty;

		[Required(ErrorMessage = "El teléfono es obligatorio")]
		[Phone]
		public string Telefono { get; set; } = string.Empty;

		[EmailAddress]
		public string? Correo { get; set; }

		[Required]
		public int EspecialidadId { get; set; }

		[ForeignKey("EspecialidadId")]
		public Especialidad? Especialidad { get; set; }
	}
}