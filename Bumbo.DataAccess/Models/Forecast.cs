using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.DataAccess.Models
{
    public class Forecast : IDataModel
    {
	    [Key]
	    public int BranchId { get; set; }

	    [Key]
		[DataType(DataType.Date)]
        public DateTime Date { get; set; }

		[Key]
		[StringLength(30)]
        public string DepartmentName { get; set; }

        public int? CustomersExpected { get; set; }

        public int? ColiExpected { get; set; }

		[Required]
		public float EstimatedHours { get; set; }

		[NotMapped]
		public Branch Branch { get; set; }

		[NotMapped]
		public Department Department { get; set; }
    }
}
