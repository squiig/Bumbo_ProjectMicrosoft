using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.Data.Models
{
    public class Department
    {
        [Key]
        [MaxLength(30)]
        public string Name { get; set; }

        public ICollection<Forecast> Forecasts { get; set; }
        public ICollection<DepartmentEmployees> Employees { get; set; }
        public ICollection<ShiftPlanned> ShiftsPlanned { get; set; }
        public ICollection<ShiftWorked> ShiftsWorked { get; set; }
	}
}
