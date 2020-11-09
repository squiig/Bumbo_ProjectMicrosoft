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

        public virtual Employee Employee { get; set; }

        [Key]
        public Department Department { get; set; }
    }
}
