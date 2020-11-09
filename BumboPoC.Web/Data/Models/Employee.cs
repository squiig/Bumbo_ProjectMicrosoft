using System;
using System.ComponentModel.DataAnnotations;

namespace BumboPoC.Web.Data.Models
{
    public class Employee
    {
        [Key]
        [MaxLength(50)]
        public string BID { get; set; }

        [MaxLength(30)]
        public string FirstName { get; set; }

        [MaxLength(30)]
        public string LastName { get; set; } 
        
        [MaxLength(8)] 
        public string Infix { get; set; }
        
        public DateTime Birthdate { get; set; }
        
        [MaxLength(7)]
        public string PostalCode { get; set; }
        
        [MaxLength(4)]
        public string HouseNumber { get; set; }
        
        [MaxLength(12)]
        public string PhoneNumber { get; set; }
        
        [MaxLength(45)]
        public string Email { get; set; }
        
        public DateTime EmployedSince { get; set; }

        [MaxLength(2)]
        public int Scale { get; set; }

        public bool IsSick { get; set; }
        
        public Function Function { get; set; }
        
        public Branches Branches { get; set; }
    }
}