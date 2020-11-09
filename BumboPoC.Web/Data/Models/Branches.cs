using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BumboPoC.Web.Data.Models
{
    public class Branches
    {
        public int BranchesId { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string PostalCode { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public string HouseNumber { get; set; }
        public string Addition { get; set; }
        public float? ShelfMeters { get; set; }
        public ICollection<Forecasts> Forecasts { get; set; }
        public ICollection<Norms> Norms { get; set; }
        
        public ICollection<Employee> Employees { get; set; }
    }
}
