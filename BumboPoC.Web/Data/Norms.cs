using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BumboPoC.Web.Data
{
    public class Norms
    {
        public int NormsId { get; set; }
        public int BranchesId { get; set; }
        public Branches Branche { get; set; }
        public string DepartmentName { get; set; }
        public Departments Department { get; set; }
        [Required]
        public string Task { get; set; }
        [Required]
        public string Description { get; set; }
        public double minutes { get; set; }
        public int amount { get; set; }
    }
}
