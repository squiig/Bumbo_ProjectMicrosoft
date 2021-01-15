using Bumbo.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bumbo.DataAccess.Helpers
{
	public static class SeedLib
	{
		public const string DEFAULT_PASSWORD = "Test1234-";

		public static readonly Function managerFunction = new Function() { Name = Roles.MANAGER };
		public static readonly Function employeeFunction = new Function() { Name = Roles.EMPLOYEE };

		public static readonly Department kassaDepartment = new Department() { Name = Departments.CASH_DESK };
		public static readonly Department versDepartment = new Department() { Name = Departments.FRESH };
		public static readonly Department vakkenvullenDepartment = new Department() { Name = Departments.STOCKING };

		public static readonly Branch[] branches = new Branch[]
		{
			new Branch()
			{
				Id = 1,
				Name = "Bumbo Job",
				City = "Den Bosch",
				PostalCode = "1234 AB",
				Address = "Sesamstraat",
				HouseNumber = "42",
				ShelfMeters = 200
			},
			new Branch()
			{
				Id = 2,
				Name = "Bumbo Marten",
				City = "Eindhoven",
				PostalCode = "5652 AC",
				Address = "Esamstraat",
				HouseNumber = "43",
				ShelfMeters = 250
			},
			new Branch()
			{
				Id = 3,
				Name = "Bumbo Stan",
				City = "Eindhoven",
				PostalCode = "5652 AC",
				Address = "Esamstraat",
				HouseNumber = "44",
				ShelfMeters = 300
			},
			new Branch()
			{
				Id = 4,
				Name = "Bumbo Melvin",
				City = "Eindhoven",
				PostalCode = "5652 AC",
				Address = "Esamstraat",
				HouseNumber = "45",
				ShelfMeters = 350
			},
			new Branch()
			{
				Id = 5,
				Name = "Bumbo Thomas",
				City = "Eindhoven",
				PostalCode = "5652 AC",
				Address = "Esamstraat",
				HouseNumber = "46",
				ShelfMeters = 400
			},
			new Branch()
			{
				Id = 6,
				Name = "Bumbo Hintham",
				City = "Rosmalen",
				PostalCode = "5246 BR",
				Address = "Pastoor van Thiellaan",
				HouseNumber = "16-22",
				ShelfMeters = 120
			}
		};

		public static readonly OpeningHours[] openingHours = new OpeningHours[]
		{
			new OpeningHours() { BranchId = 1, TimeOpen = new DateTime(1969, 1, 1), TimeClosed = null },
			new OpeningHours() { BranchId = 2, TimeOpen = new DateTime(1969, 1, 1), TimeClosed = null },
			new OpeningHours() { BranchId = 3, TimeOpen = new DateTime(1969, 1, 1), TimeClosed = null },
			new OpeningHours() { BranchId = 4, TimeOpen = new DateTime(1969, 1, 1), TimeClosed = null },
			new OpeningHours() { BranchId = 5, TimeOpen = new DateTime(1969, 1, 1), TimeClosed = null },
			new OpeningHours() { BranchId = 6, TimeOpen = new DateTime(2021, 1, 18, 8, 0, 0), TimeClosed = new DateTime(2021, 1, 18, 21, 0, 0) },
			new OpeningHours() { BranchId = 6, TimeOpen = new DateTime(2021, 1, 19, 8, 0, 0), TimeClosed = new DateTime(2021, 1, 19, 21, 0, 0) },
			new OpeningHours() { BranchId = 6, TimeOpen = new DateTime(2021, 1, 20, 8, 0, 0), TimeClosed = new DateTime(2021, 1, 20, 21, 0, 0) },
			new OpeningHours() { BranchId = 6, TimeOpen = new DateTime(2021, 1, 21, 8, 0, 0), TimeClosed = new DateTime(2021, 1, 21, 21, 0, 0) },
			new OpeningHours() { BranchId = 6, TimeOpen = new DateTime(2021, 1, 22, 8, 0, 0), TimeClosed = new DateTime(2021, 1, 22, 21, 0, 0) },
			new OpeningHours() { BranchId = 6, TimeOpen = new DateTime(2021, 1, 23, 8, 0, 0), TimeClosed = new DateTime(2021, 1, 23, 21, 0, 0) },
			new OpeningHours() { BranchId = 6, TimeOpen = new DateTime(2021, 1, 24, 9, 0, 0), TimeClosed = new DateTime(2021, 1, 24, 19, 0, 0) }
		};

		public static readonly Norm[] norms = new Norm[]
		{
			new Norm() { Id = 1, Task = "Coli uitladen", Description = "5 minuten", Minutes = 5, Amount = 1 },
			new Norm() { Id = 2, Task = "Vakken vullen", Description = "30 minuten per coli", Minutes = 30, Amount = 1 },
			new Norm() { Id = 3, Task = "Kassa", Description = "1 Kassiere 30 klanten per uur", Amount = 30 },
			new Norm() { Id = 4, Task = "Vers", Description = "1 medewerker per 100 klanten per uur", Amount = 100 },
			new Norm() { Id = 5, Task = "Spiegelen", Description = "30 seconde per meter", Minutes = 1, Amount = 2 }
		};

		// Branch-specific norm deviations
		public static readonly BranchNorms branchNorm = new BranchNorms
		{
			BranchId = branches[0].Id,
			NormId = norms[1].Id,
			Minutes = norms[1].Minutes * 2,
			Amount = norms[1].Amount * 2,
			Description = norms[1].Description
		};

		public static readonly Employee[] managers = new Employee[]
		{
			new Employee()
			{
				Id = Guid.NewGuid().ToString(),
				FirstName = "Bumbo",
				LastName = "Hintham",
				Birthdate = new DateTime(2000, 1, 1),
				PostalCode = "1234 AB",
				HouseNumber = "16",
				PhoneNumber = "0612345678",
				Email = "hintham@example.com",
				EmploymentDate = new DateTime(2020, 1, 1),
				Scale = 1,
				FunctionName = Roles.MANAGER,
				IsSick = false
			},
			new Employee()
			{
				Id = Guid.NewGuid().ToString(),
				FirstName = "Job",
				LastName = "Rapati",
				Birthdate = new DateTime(2000, 1, 1),
				PostalCode = "1234 AB",
				HouseNumber = "11",
				PhoneNumber = "0612345678",
				Email = "job@example.com",
				EmploymentDate = new DateTime(2020, 1, 1),
				Scale = 42,
				FunctionName = Roles.MANAGER,
				IsSick = false
			},
			new Employee()
			{
				Id = Guid.NewGuid().ToString(),
				FirstName = "Marten",
				LastName = "Broers",
				Birthdate = new DateTime(2000, 1, 1),
				PostalCode = "1234 AB",
				HouseNumber = "12",
				PhoneNumber = "0612345678",
				Email = "marten@example.com",
				EmploymentDate = new DateTime(2020, 1, 1),
				Scale = 42,
				FunctionName = Roles.MANAGER,
				IsSick = false
			},
			new Employee()
			{
				Id = Guid.NewGuid().ToString(),
				FirstName = "Stan",
				LastName = "Graafmans",
				Birthdate = new DateTime(2000, 1, 1),
				PostalCode = "1234 AB",
				HouseNumber = "13",
				PhoneNumber = "0612345678",
				Email = "stan@example.com",
				EmploymentDate = new DateTime(2020, 1, 1),
				Scale = 42,
				FunctionName = Roles.MANAGER,
				IsSick = false
			},
			new Employee()
			{
				Id = Guid.NewGuid().ToString(),
				FirstName = "Melvin",
				LastName = "Hsieh",
				Birthdate = new DateTime(2000, 1, 1),
				PostalCode = "1234 AB",
				HouseNumber = "14",
				PhoneNumber = "0612345678",
				Email = "melvin@example.com",
				EmploymentDate = new DateTime(2020, 1, 1),
				Scale = 42,
				FunctionName = Roles.MANAGER,
				IsSick = false
			},
			new Employee()
			{
				Id = Guid.NewGuid().ToString(),
				FirstName = "Thomas",
				Infix = "van",
				LastName = "Gaalen",
				Birthdate = new DateTime(2000, 1, 1),
				PostalCode = "1234 AB",
				HouseNumber = "15",
				PhoneNumber = "0612345678",
				Email = "thomas@example.com",
				EmploymentDate = new DateTime(2020, 1, 1),
				Scale = 42,
				FunctionName = Roles.MANAGER,
				IsSick = false
			}
		};

		public static readonly Employee[] employees = new Employee[]
		{
			new Employee()
			{
				FirstName = "Younger",
				LastName = "Minor",
				Birthdate = DateTime.Today.AddYears(-14),
				PostalCode = "1234 CD",
				HouseNumber = "2",
				PhoneNumber = "0623456789",
				Email = "younger@example.com",
				EmploymentDate = DateTime.Today.AddYears(-1),
				Scale = 1,
				FunctionName = Roles.EMPLOYEE,
				IsSick = false
			},
			new Employee()
			{
				FirstName = "Older",
				LastName = "Minor",
				Birthdate = DateTime.Today.AddYears(-16),
				PostalCode = "5678 AB",
				HouseNumber = "3",
				PhoneNumber = "0634567890",
				Email = "older@example.com",
				EmploymentDate = DateTime.Today.AddYears(-1),
				Scale = 1,
				FunctionName = Roles.EMPLOYEE,
				IsSick = false
			},
			new Employee()
			{
				FirstName = "Emplo",
				LastName = "Yee",
				Birthdate = DateTime.Today.AddYears(-18),
				PostalCode = "5678 CD",
				HouseNumber = "4",
				PhoneNumber = "0645678901",
				Email = "employee@example.com",
				EmploymentDate = DateTime.Today.AddYears(-1),
				Scale = 1,
				FunctionName = Roles.EMPLOYEE,
				IsSick = false
			},
			new Employee()
			{
				Id = Guid.NewGuid().ToString(),
				FirstName = "Stijn",
				LastName = "Hintham",
				Birthdate = DateTime.Today.AddYears(-15),
				PostalCode = "1234 AB",
				HouseNumber = "17",
				PhoneNumber = "0612345678",
				Email = "stijn@example.com",
				EmploymentDate = DateTime.Today.AddYears(-1),
				Scale = 42,
				FunctionName = Roles.EMPLOYEE,
				IsSick = false
			},
			new Employee()
			{
				Id = Guid.NewGuid().ToString(),
				FirstName = "Jos",
				LastName = "Hintham",
				Birthdate = DateTime.Today.AddYears(-16),
				PostalCode = "1234 AB",
				HouseNumber = "18",
				PhoneNumber = "0612345678",
				Email = "stijn@example.com",
				EmploymentDate = DateTime.Today.AddYears(-1),
				Scale = 2,
				FunctionName = Roles.EMPLOYEE,
				IsSick = false
			},
			new Employee()
			{
				Id = Guid.NewGuid().ToString(),
				FirstName = "Stefan",
				LastName = "Hintham",
				Birthdate = DateTime.Today.AddYears(-17),
				PostalCode = "1234 AB",
				HouseNumber = "19",
				PhoneNumber = "0612345678",
				Email = "stijn@example.com",
				EmploymentDate = DateTime.Today.AddYears(-1),
				Scale = 3,
				FunctionName = Roles.EMPLOYEE,
				IsSick = false
			},
			new Employee()
			{
				Id = Guid.NewGuid().ToString(),
				FirstName = "Eric",
				LastName = "Hintham",
				Birthdate = DateTime.Today.AddYears(-25),
				PostalCode = "1234 AB",
				HouseNumber = "20",
				PhoneNumber = "0612345678",
				Email = "stijn@example.com",
				EmploymentDate = DateTime.Today.AddYears(-1),
				Scale = 8,
				FunctionName = Roles.EMPLOYEE,
				IsSick = false
			}
		};
	}
}
