using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BumboPoC.Web.Data.Models
{
    public class Department
    {
        [Key]
		[MaxLength(30)]
        public string Name { get; set; }

        public ICollection<Forecast> Forecasts { get; set; }
    }
}
