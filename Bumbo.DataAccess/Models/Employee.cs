using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.DataAccess.Models
{
    public class Employee : IDataModel
	{
        [Key]
        [StringLength(50)]
        public string Id { get; set; }

		[Required]
        public string UserId { get; set; }

        [StringLength(30)]
        [Required]
        public string FirstName { get; set; }

        [StringLength(30)]
        [Required]
        public string LastName { get; set; }

        [StringLength(8)]
        public string Infix { get; set; }

        [Required]
		[DataType(DataType.Date)]
        public DateTime Birthdate { get; set; }

        [StringLength(7)]
        [Required]
        public string PostalCode { get; set; }

        [StringLength(4)]
        [Required]
        public string HouseNumber { get; set; }

        [StringLength(12)]
        [Required]
        public string PhoneNumber { get; set; }

        [StringLength(45)]
        [Required]
        public string Email { get; set; }

        [Required]
		[DataType(DataType.Date)]
        public DateTime EmploymentDate { get; set; }

        [Required]
		[Range(0, 99)]
        public short Scale { get; set; }

		[Required]
		public string FunctionName { get; set; }

		[NotMapped]
        public Function Function { get; set; }

        [Required]
        public int BranchId { get; set; }

		[NotMapped]
        public Branch Branch { get; set; }

        public bool IsSick { get; set; }

		public string Avatar { get; set; } = "default";

		public ICollection<Availability> Availability { get; set; }

        public ICollection<Vacation> Vacations { get; set; }

        public ICollection<ShiftPlanned> ShiftPlanned { get; set; }
        public ICollection<ShiftWorked> ShiftWorked { get; set; }
        public ICollection<DepartmentEmployees> Departments { get; set; }
        public ICollection<SchoolSchedule> SchoolSchedules { get; set; }
        public ICollection<CheckIn> CheckIns { get; set; }

		[NotMapped]
        public IdentityUser User { get; set; }

		public Employee()
		{

		}

		public Employee(Employee employee)
		{
			Id = employee.Id;
			FirstName = employee.FirstName;
			Infix = employee.Infix;
			LastName = employee.LastName;
			Birthdate = employee.Birthdate;
			PostalCode = employee.PostalCode;
			HouseNumber = employee.HouseNumber;
			PhoneNumber = employee.PhoneNumber;
			Email = employee.Email;
			EmploymentDate = employee.EmploymentDate;
			Scale = employee.Scale;
			UserId = employee.UserId;
			BranchId = employee.BranchId;
			FunctionName = employee.FunctionName;
			IsSick = employee.IsSick;
			Avatar = employee.Avatar;
		}
	}
}
