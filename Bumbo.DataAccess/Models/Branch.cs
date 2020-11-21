using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.DataAccess.Models
{
    public class Branch : IDataModel
	{
        public int Id { get; set; }
        public string Name { get; set; }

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

        public ICollection<Forecast> Forecasts { get; set; }
        public ICollection<BranchNorms> BranchNorms { get; set; }
        public ICollection<Employee> Employees { get; set; }
        public ICollection<OpeningHours> OpeningHours { get; set; }
	}
}
