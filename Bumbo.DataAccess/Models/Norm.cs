using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.DataAccess.Models
{
	public class Norm : IDataModel
	{
		public int Id { get; set; }

		[NotMapped]
		public ICollection<BranchNorms> BranchNorms { get; set; }

		[Required]
		[StringLength(45)]
		public string Task { get; set; }

		[Required]
		[StringLength(1024)]
		[DataType(DataType.Text)]
		public string Description { get; set; }

		[Range(1, double.MaxValue, ErrorMessage ="Het aantal minuten van een normering is minimaal 1")]
		public float? Minutes { get; set; }

		[Range(1, double.MaxValue, ErrorMessage = "Het aantal van een normering is minimaal 1")]
		public int? Amount { get; set; }
	}
}
