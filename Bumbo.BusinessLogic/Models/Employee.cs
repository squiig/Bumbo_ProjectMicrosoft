using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bumbo.BusinessLogic.Models
{
	public class Employee
	{
		public string FirstName { get; set; }

		public string Infix { get; set; }

		public string LastName { get; set; }

		public DateTime Birthdate { get; set; }

		public string PostalCode { get; set; }

		public string HouseNumber { get; set; }

		public string PhoneNumber { get; set; }

		public string Email { get; set; }

		public DateTime EmploymentDate { get; set; }

		public short Scale { get; set; }

		public string Function { get; set; }

		public string Password { get; set; }

		public static implicit operator Bumbo.DataAccess.Models.Employee(Employee employee)
		{
			return new Bumbo.DataAccess.Models.Employee()
			{
				FirstName = employee.FirstName,
				Infix = employee.Infix,
				LastName = employee.LastName,
				Birthdate = employee.Birthdate,
				Email = employee.Email,
				EmploymentDate = employee.EmploymentDate,
				FunctionName = employee.Function,
				HouseNumber = employee.HouseNumber,
				PhoneNumber = employee.PhoneNumber,
				PostalCode = employee.PostalCode,
				Scale = employee.Scale
			};
		}
	}
}
