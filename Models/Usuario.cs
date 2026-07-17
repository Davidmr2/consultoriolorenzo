using System.ComponentModel.DataAnnotations;

namespace Consultoriolorenzo.Models
{
	public class Usuario
	{
		[Key]
		public int Id { get; set; }

		[Required(ErrorMessage = "El nombre de usuario es obligatorio")]
		[StringLength(50)]
		public string Username { get; set; } = string.Empty;

		[Required(ErrorMessage = "La contraseña es obligatoria")]
		[StringLength(100)]
		public string Password { get; set; } = string.Empty;

		[Required(ErrorMessage = "El nombre completo es obligatorio")]
		[StringLength(100)]
		public string NombreCompleto { get; set; } = string.Empty;

		[Required]
		[EmailAddress]
		public string Correo { get; set; } = string.Empty;

		[Required]
		[StringLength(20)]
		public string Rol { get; set; } = "Administrador";
	}
}