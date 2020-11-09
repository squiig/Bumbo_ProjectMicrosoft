using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.Data.Models
{
	public class CheckIn
	{
		[Key]
		[MaxLength(50)]
		public string TokenUUID { get; set; }
		[Key]
		public DateTime In { get; set; }

		public DateTime? Out { get; set; }

		public Token Token { get; set; }
	}
}
