using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.ViewModels
{
	public class NormViewModel
	{
		public int? NormId { get; set; }
		public ICollection<int> Norms { get; set; }
	}
}
