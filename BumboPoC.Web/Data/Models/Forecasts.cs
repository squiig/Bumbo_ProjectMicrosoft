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
		public Branches Branch { get; set; }
        [Key]
        public DateTime Date { get; set; }
		[Key]
		public string DepartmentName { get; set; }
        public Departments Department { get; set; }
		[Required]
        public int? Customers_Expected { get; set; }
		[Required]
        public int? Coli_Expected { get; set; }
		[Required]
        public TimeSpan Hours_Needed { get; set; }
    }
}
