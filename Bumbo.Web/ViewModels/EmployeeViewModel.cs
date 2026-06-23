using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Employee = Bumbo.BusinessLogic.Models.Employee;

namespace Bumbo.Web.ViewModels
{
	public class EmployeeViewModel
	{
		public string UserId { get; set; }
		public string Id { get; set; }

		[Display(Name = "Voornaam")]
		[StringLength(30), Required]
		public string FirstName { get; set; }

		[Display(Name = "Tussenvoegsel")]
		[StringLength(8)]
		public string Infix { get; set; }

		[Display(Name = "Achternaam")]
		[StringLength(30), Required]
		public string LastName { get; set; }

		[Display(Name = "Geboortedatum")]
		public DateTime BirthDate { get; set; }

		[Display(Name = "Postcode")]
		[StringLength(7), Required]
		public string PostalCode { get; set; }

		[Display(Name = "Huisnummer")]
		[StringLength(4), Required]
		public string HouseNumber { get; set; }

		[Display(Name = "Telefoonnummer")]
		[StringLength(12), Required]
		public string PhoneNumber { get; set; }

		[StringLength(45), Required, EmailAddress]
		public string Email { get; set; }

		[Display(Name = "Datum indiensttreding")]
		[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd-MM-yyyy}"), Required]
		public DateTime EmploymentDate { get; set; }

		[Display(Name = "Schaal")]
		[Range(0, 99), Required]
		public short Scale { get; set; }

		[Display(Name = "Functie"), Required]
		public string Function { get; set; }

		[Display(Name = "Vers")]
		public bool Fresh { get; set; }

		[Display(Name = "Kassa")]
		public bool Cash { get; set; }

		[Display(Name = "Vakkenvullen")]
		public bool Shelves { get; set; }

		[Required]
		public List<SelectListItem> Functions { get; set; } = new List<SelectListItem>();

		public EmployeeViewModel()
		{

		}

		public EmployeeViewModel(Bumbo.DataAccess.Models.Employee employee)
		{
			UserId = employee.UserId;
			Id = employee.Id;
			FirstName = employee.FirstName;
			Infix = employee.Infix;
			LastName = employee.LastName;
			BirthDate = employee.Birthdate;
			Email = employee.Email;
			EmploymentDate = employee.EmploymentDate;
			Function = employee.FunctionName;
			HouseNumber = employee.HouseNumber;
			PhoneNumber = employee.PhoneNumber;
			PostalCode = employee.PostalCode;
			Scale = employee.Scale;
		}

		public static implicit operator Employee(EmployeeViewModel viewModel)
		{
			return new Employee()
			{
				FirstName = viewModel.FirstName,
				Infix = viewModel.Infix,
				LastName = viewModel.LastName,
				Birthdate = viewModel.BirthDate,
				Email = viewModel.Email,
				EmploymentDate = viewModel.EmploymentDate,
				Function = viewModel.Function,
				HouseNumber = viewModel.HouseNumber,
				PhoneNumber = viewModel.PhoneNumber,
				PostalCode = viewModel.PostalCode,
				Scale = viewModel.Scale
			};
		}

		public void SetDepartments(ICollection<DepartmentEmployees> departmentEmployeesCollection)
		{
			foreach (DepartmentEmployees departmentEmployees in departmentEmployeesCollection)
			{
				if (departmentEmployees.DepartmentName.Equals(Departments.FRESH))
				{
					Fresh = true;
				}
				if (departmentEmployees.DepartmentName.Equals(Departments.STOCKING))
				{
					Shelves = true;
				}
				if (departmentEmployees.DepartmentName.Equals(Departments.CASH_DESK))
				{
					Cash = true;
				}
			}
		}
	}
}
