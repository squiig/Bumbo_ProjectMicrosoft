using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BumboPoC.Web.Data.Models
{
    public class Norms
    {
        public int NormsId { get; set; }
        public int BranchesId { get; set; }
        public Branches Branch { get; set; }
        [Required] public string Task { get; set; }
        [Required] public string Description { get; set; }
        public double Minutes { get; set; }
        public int Amount { get; set; }

        public double StockingShelvesHoursOfWork(int amount) => amount * Minutes / 60;

        public double HoursOfWorkOnDepartment(int customers) => customers / Amount;

        public double Mirroring(float meters) => meters / Amount * Minutes;
    }
}
