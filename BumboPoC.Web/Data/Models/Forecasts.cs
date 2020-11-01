using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BumboPoC.Web.Data.Models
{
    public class Forecasts
    {
        public int BranchesId { get; set; }
        public Branches Branch { get; set; }
        public string DepartmentName { get; set; }
        public Departments Department { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Hours_Needed { get; set; }
    }
}
