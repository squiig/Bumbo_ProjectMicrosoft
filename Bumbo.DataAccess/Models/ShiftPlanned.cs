using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bumbo.DataAccess.Models
{
    public class ShiftPlanned : IShift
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

        public bool IsPublished { get; set; }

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

		[NotMapped]
		public double Pause { get; set; }
    }
}
