using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.Data.Models
{
	public class SchoolSchedule
	{
		[Key]
		[MaxLength(50)]
		public string EmployeeId { get; set; }
		[Key]
		[DataType(DataType.Date)]
		public DateTime Date { get; set; }
		[Required]
		public float Hours { get; set; }

		public Employee Employee { get; set; }
	}
}
