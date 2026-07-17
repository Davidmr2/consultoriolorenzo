using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Consultoriolorenzo.Models
{
	public class HorarioDentista
	{
		[Key]
		public int Id { get; set; }

		[Required]
		public int DentistaId { get; set; }

		[ForeignKey("DentistaId")]
		public Dentista? Dentista { get; set; }

		[Required]
		public DayOfWeek Dia { get; set; }

		[Required]
		public TimeSpan HoraInicio { get; set; }

		[Required]
		public TimeSpan HoraFin { get; set; }
	}
}