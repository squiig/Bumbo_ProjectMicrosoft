using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.DataAccess.Models
{
    public class DepartmentEmployees : IDataModel
    {
		[Key]
        [StringLength(50)]
        public string EmployeeId { get; set; }

		[Key]
		[StringLength(30)]
        public string DepartmentName { get; set; }

		[NotMapped]
        public Employee Employee { get; set; }
		[NotMapped]
        public Department Department { get; set; }
    }
}
