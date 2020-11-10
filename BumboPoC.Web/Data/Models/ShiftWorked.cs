using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace Bumbo.Web.Data.Models
{
    public class ShiftWorked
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
        
        public bool IsApproved { get; set; }
    }
}
