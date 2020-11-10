using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.Data.Models
{
    public class Forecast
    {
		[Key]
        public int BranchId { get; set; }
        [Key]
		[DataType(DataType.Date)]
        public DateTime Date { get; set; }
		[Key]
		[MaxLength(30)]
        public string DepartmentName { get; set; }
        public int? CustomersExpected { get; set; }
        public int? ColiExpected { get; set; }
		[Required]
		public float EstimatedHours { get; set; }

		public Branch Branch { get; set; }
		public Department Department { get; set; }
    }
}
