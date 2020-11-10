using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.Data.Models
{
    public class DepartmentEmployees
    {
        [Key]
        [MaxLength(50)]
        public string EmployeeId { get; set; }
		[Key]
		[MaxLength(30)]
        public string DepartmentName { get; set; }

        public virtual Employee Employee { get; set; }
        public Department Department { get; set; }
    }
}
