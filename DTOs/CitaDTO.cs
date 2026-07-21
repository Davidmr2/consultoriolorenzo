namespace Consultoriolorenzo.DTOs
{
	public class CitaDTO
	{
		public int PacienteId { get; set; }

		public int DentistaId { get; set; }

		public int ServicioId { get; set; }

		public int MotivoId { get; set; }

		public int ConsultorioId { get; set; }

		public DateTime FechaCita { get; set; }

		public TimeSpan HoraCita { get; set; }
	}
}