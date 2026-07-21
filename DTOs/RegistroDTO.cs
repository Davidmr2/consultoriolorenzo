namespace Consultoriolorenzo.DTOs
{
	public class RegistroDTO
	{
		public string Username { get; set; } = string.Empty;

		public string Password { get; set; } = string.Empty;

		public string NombreCompleto { get; set; } = string.Empty;

		public string Correo { get; set; } = string.Empty;

		public string Rol { get; set; } = "Administrador";
	}
}