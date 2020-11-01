using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BumboPoC.Web.Data.Models
{
    public class Departments
    {
        [Key]
        public string Name { get; set; }

        public ICollection<Forecasts> Forecasts { get; set; }
    }
}
