using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.Data.Models
{
    public class Norm
    {
        public int Id { get; set; }

        public int? BranchId { get; set; }
        public Branch Branch { get; set; }

        [Required]
		[MaxLength(45)]
        public string Task { get; set; }

        [Required]
		[MaxLength(1024)]
		[DataType(DataType.Text)]
        public string Description { get; set; }

        public float? Minutes { get; set; }

        public int? Amount { get; set; }

		// these need to be moved to the logic layer later
        public float? StockingShelvesHoursOfWork(int amount) => Minutes.HasValue ? amount * Minutes / 60 : null;

        public float? HoursOfWorkOnDepartment(int customers) => Amount.HasValue ? customers / Amount : null;

        public float? Mirroring(float meters) => Amount.HasValue && Minutes.HasValue ? meters / Amount * Minutes : null;
    }
}
