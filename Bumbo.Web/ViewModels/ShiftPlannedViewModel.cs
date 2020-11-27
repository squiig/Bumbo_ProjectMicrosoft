using System;
using Bumbo.DataAccess.Models;

namespace Bumbo.Web.ViewModels
{
	public class ShiftPlannedViewModel
	{
		public string EmployeeId { get; set; }
		public Employee Employee { get; set; }
		public string DepartmentName { get; set; }
		public Department Department { get; set; }
		public DateTime Begin { get; set; }
		public DateTime End { get; set; }
		public bool IsPublished { get; set; }
	}
}
