using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.DataAccess.Models
{
	public class Token : IDataModel
	{
		[Key]
		[StringLength(50)]
		public string UUID { get; set; }

		public Employee Employee { get; set; }

		public ICollection<CheckIn> CheckIns { get; set; }
	}
}
