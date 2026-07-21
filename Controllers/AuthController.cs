
using Consultoriolorenzo.Data;
using Consultoriolorenzo.DTOs;
using Consultoriolorenzo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Consultoriolorenzo.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		private readonly AppDbContext _context;
		private readonly IConfiguration _configuration;

		public AuthController(AppDbContext context, IConfiguration configuration)
		{
			_context = context;
			_configuration = configuration;
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login(LoginDTO login)
		{
			var usuario = await _context.Usuarios.FirstOrDefaultAsync(x =>
				x.Username == login.Username &&
				x.Password == login.Password);

			if (usuario == null)
				return Unauthorized("Usuario o contraseña incorrectos.");

			var claims = new[]
			{
				new Claim(ClaimTypes.Name, usuario.Username),
				new Claim(ClaimTypes.Role, usuario.Rol)
			};

			var key = new SymmetricSecurityKey(
				Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

			var credenciales = new SigningCredentials(
				key,
				SecurityAlgorithms.HmacSha256);

			var token = new JwtSecurityToken(
				issuer: _configuration["Jwt:Issuer"],
				audience: _configuration["Jwt:Audience"],
				claims: claims,
				expires: DateTime.Now.AddHours(2),
				signingCredentials: credenciales);

			return Ok(new
			{
				token = new JwtSecurityTokenHandler().WriteToken(token)
			});
		}

		[HttpPost("registrar")]
		public async Task<IActionResult> Registrar(RegistroDTO registro)
		{
			if (await _context.Usuarios.AnyAsync(x => x.Username == registro.Username))
				return BadRequest("El usuario ya existe.");

			var usuario = new Usuario
			{
				Username = registro.Username,
				Password = registro.Password,
				NombreCompleto = registro.NombreCompleto,
				Correo = registro.Correo,
				Rol = registro.Rol
			};

			_context.Usuarios.Add(usuario);
			await _context.SaveChangesAsync();

			return Ok("Usuario registrado correctamente.");
		}
	}
}