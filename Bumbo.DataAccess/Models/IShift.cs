using System;
using System.Collections.Generic;
using System.Text;

namespace Bumbo.DataAccess.Models
{
	public interface IShift : IDataModel
	{
		public DateTime Begin { get; set; }

		public DateTime End { get; set; }

		public string EmployeeId { get; set; }

		public string DepartmentName { get; set; }

		public Employee Employee { get; set; }

		public Department Department { get; set; }
	}
}
