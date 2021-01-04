using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;

namespace Bumbo.DataAccess.Models
{
    public class ShiftWorked : IShift
	{
        [Key]
        public DateTime Begin { get; set; }

        [Key]
        public DateTime End { get; set; }

        [Key]
        [StringLength(50)]
        public string EmployeeId { get; set; }

		[Key]
        [StringLength(30)]
        public string DepartmentName { get; set; }

		public bool IsApproved { get; set; }

		[NotMapped]
        public Employee Employee { get; set; }

        [NotMapped]
        public Department Department { get; set; }

        [NotMapped]
        [DataType(DataType.Time)]
        public DateTime BeginTime { get; set; }

        [NotMapped]
        [DataType(DataType.Time)]
        public DateTime EndTime { get; set; }
	}
}
