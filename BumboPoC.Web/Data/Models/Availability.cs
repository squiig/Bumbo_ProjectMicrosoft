using System;
using System.ComponentModel.DataAnnotations;

namespace Bumbo.Web.Data.Models
{
    public class Availability
    {
        // [Key]
        // public int EmployeeId { get; set; }
        //TODO: als een error uncomment boven
        [Key] 
        public virtual Employee Employee { get; set; }
        
        [Key]
        public DateTime Start { get; set; }

        [Key]
        public DateTime End { get; set; }
    }
}