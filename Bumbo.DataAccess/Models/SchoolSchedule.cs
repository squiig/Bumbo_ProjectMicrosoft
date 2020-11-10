using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.DataAccess.Models
{
	public class SchoolSchedule : IDataModel
	{
		[Key]
		[StringLength(50)]
		public string EmployeeId { get; set; }

		[Key]
		[DataType(DataType.Date)]
		public DateTime Date { get; set; }

		[Required]
		public float Hours { get; set; }

		[NotMapped]
		public Employee Employee { get; set; }
	}
}
