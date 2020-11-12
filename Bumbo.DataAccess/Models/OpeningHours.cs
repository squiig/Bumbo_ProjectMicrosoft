using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;

namespace Bumbo.DataAccess.Models
{
	public class OpeningHours : IDataModel
	{
		[Key]
		public int BranchId { get; set; }
		[Key]
		public DateTime TimeOpen { get; set; }

		public DateTime? TimeClosed { get; set; }

		[NotMapped]
		public Branch Branch { get; set; }
	}
}
