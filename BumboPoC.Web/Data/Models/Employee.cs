using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Bumbo.Web.Data.Models
{
    public class Employee
    {
        [Key]
        [MaxLength(50)]
        [Required]
        public string BID { get; set; }

		[Key]
        public int UserId { get; set; }

        [MaxLength(30)]
        [Required]
        public string FirstName { get; set; }

        [MaxLength(30)]
        [Required]
        public string LastName { get; set; } 
        
        [MaxLength(8)] 
        public string Infix { get; set; }
        
        [Required]
        public DateTime Birthdate { get; set; }
        
        [MaxLength(7)]
        [Required]
        public string PostalCode { get; set; }
        
        [MaxLength(4)]
        [Required]
        public string HouseNumber { get; set; }
        
        [MaxLength(12)]
        [Required]
        public string PhoneNumber { get; set; }
        
        [MaxLength(45)]
        [Required]
        public string Email { get; set; }
        
        [Required]
		[DataType(DataType.Date)]
        public DateTime EmploymentDate { get; set; }

        [Required]
        public short Scale { get; set; }

		[Required]
		[MaxLength(45)]
        public string FunctionName { get; set; }

		[Required]
        public int BranchId { get; set; }

        public bool IsSick { get; set; }
        
        public Function Function { get; set; }
        public Branch Branch { get; set; }
        
        public ICollection<Availability> Availability { get; set; }
        
        public ICollection<Vacation> Vacations { get; set; }
        
        public ICollection<ShiftPlanned> ShiftPlanned { get; set; }
        public ICollection<ShiftWorked> ShiftWorked { get; set; }
        public ICollection<DepartmentEmployees> Departments { get; set; }
    
        public ICollection<SchoolSchedule> SchoolSchedules { get; set; }
        public ICollection<Token> Tokens { get; set; }
	}
}
