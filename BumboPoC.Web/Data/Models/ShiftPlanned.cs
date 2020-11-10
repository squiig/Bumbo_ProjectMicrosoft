using System;
using System.ComponentModel.DataAnnotations;

namespace Bumbo.Web.Data.Models
{
    public class ShiftPlanned
    {
        
        [Key]
        public DateTime Begin { get; set; }
        
        [Key]
        public DateTime End { get; set; }
        
        [Key]
        public int EmployeeId { get; set; }
        
        public virtual Employee Employee { get; set; }
        
        [Key]
        public Department Department { get; set; }
        
        public bool IsPublished { get; set; }
    }
}
