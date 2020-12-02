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
		public DateTime Start { get; set; }

		[Required]
		public DateTime End { get; set; }

		[NotMapped]
		public Employee Employee { get; set; }
	}
}
