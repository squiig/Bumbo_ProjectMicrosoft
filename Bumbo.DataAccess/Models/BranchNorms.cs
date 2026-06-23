using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Bumbo.DataAccess.Models
{
	public class BranchNorms
	{
		[Key]
		public int BranchId { get; set; }
		[Key]
		public int NormId { get; set; }

		[Required]
		[StringLength(1024)]
		[DataType(DataType.Text)]
		public string Description { get; set; }

		[NotMapped]
		public Branch Branch { get; set; }
		[NotMapped]
		public Norm Norm { get; set; }
		public float? Minutes { get; set; }

		public int? Amount { get; set; }
	}
}
