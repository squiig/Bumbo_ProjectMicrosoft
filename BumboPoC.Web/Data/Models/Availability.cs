using System;
using System.ComponentModel.DataAnnotations;

namespace Bumbo.Web.Data.Models
{
    public class Availability
    {
        [Key]
		[MaxLength(50)]
        public string EmployeeId { get; set; }
        
        public virtual Employee Employee { get; set; }
        
        [Key]
        public DateTime Start { get; set; }

        [Key]
        public DateTime End { get; set; }
    }
}
