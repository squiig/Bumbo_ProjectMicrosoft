using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;

namespace Bumbo.Web.Data.Models
{
	public class OpeningHours
	{
		[Key]
		public int BranchId { get; set; }
		[Key]
		public DateTime TimeOpen { get; set; }

		public DateTime? TimeClosed { get; set; }

		public Branch Branch { get; set; }
	}
}
