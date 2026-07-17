using System.ComponentModel.DataAnnotations;

namespace Consultoriolorenzo.Models
{
	public class Paciente
	{
		[Key]
		public int Id { get; set; }

		[Required(ErrorMessage = "El nombre es obligatorio")]
		[StringLength(100)]
		public string Nombre { get; set; } = string.Empty;

		[Required(ErrorMessage = "El apellido es obligatorio")]
		[StringLength(100)]
		public string Apellido { get; set; } = string.Empty;

		[Required(ErrorMessage = "La cédula es obligatoria")]
		[StringLength(20)]
		public string Cedula { get; set; } = string.Empty;

		[Required]
		public DateTime FechaNacimiento { get; set; }

		[Required]
		[Phone]
		public string Telefono { get; set; } = string.Empty;

		[EmailAddress]
		public string? Correo { get; set; }

		[Required]
		public string Direccion { get; set; } = string.Empty;
	}
}