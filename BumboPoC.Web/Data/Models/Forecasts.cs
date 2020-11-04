using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BumboPoC.Web.Data.Models
{
    public class Forecasts
    {
		[Key]
        public int BranchesId { get; set; }
        [Key]
        public DateTime Date { get; set; }
        public int CustomersExpected { get; set; }
        public int ColiExpected { get; set; }
		public float EstimatedHours_Vers { get; set; }
		public float EstimatedHours_Vakkenvullen { get; set; }
		public float EstimatedHours_Kassa { get; set; }

		public Branches Branch { get; set; }
	}
}
