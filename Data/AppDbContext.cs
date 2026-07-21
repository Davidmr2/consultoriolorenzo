using Consultoriolorenzo.Models;
using Microsoft.EntityFrameworkCore;

namespace Consultoriolorenzo.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options)
			: base(options)
		{
		}

		public DbSet<Paciente> Pacientes { get; set; }

		public DbSet<Especialidad> Especialidades { get; set; }

		public DbSet<Dentista> Dentistas { get; set; }

		public DbSet<Servicio> Servicios { get; set; }

		public DbSet<Motivo> Motivos { get; set; }

		public DbSet<Consultorio> Consultorios { get; set; }

		public DbSet<HorarioDentista> HorariosDentistas { get; set; }

		public DbSet<Usuario> Usuarios { get; set; }

		public DbSet<Cita> Citas { get; set; }
	}
}