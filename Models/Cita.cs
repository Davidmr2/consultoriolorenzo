using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Consultoriolorenzo.Models
{
	public class Cita
	{
		[Key]
		public int Id { get; set; }

		[Required]
		public int PacienteId { get; set; }

		[ForeignKey("PacienteId")]
		public Paciente? Paciente { get; set; }

		[Required]
		public int DentistaId { get; set; }

		[ForeignKey("DentistaId")]
		public Dentista? Dentista { get; set; }

		[Required]
		public int ServicioId { get; set; }

		[ForeignKey("ServicioId")]
		public Servicio? Servicio { get; set; }

		[Required]
		public int MotivoId { get; set; }

		[ForeignKey("MotivoId")]
		public Motivo? Motivo { get; set; }

		[Required]
		public int ConsultorioId { get; set; }

		[ForeignKey("ConsultorioId")]
		public Consultorio? Consultorio { get; set; }

		[Required]
		public DateTime FechaCita { get; set; }

		[Required]
		public TimeSpan HoraCita { get; set; }

		[NotMapped]
		public int DiasRestantes
		{
			get
			{
				return (FechaCita.Date - DateTime.Today).Days;
			}
		}

		[NotMapped]
		public string Estado
		{
			get
			{
				if (FechaCita.Date > DateTime.Today)
					return "Pendiente";

				if (FechaCita.Date == DateTime.Today)
					return "En Proceso";

				return "Finalizada";
			}
		}
	}
}