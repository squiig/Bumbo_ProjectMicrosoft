using Bumbo.BusinessLogic.Legal.GeneralLaborLaw;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Claims;

namespace Bumbo.BusinessLogic
{
	public class EmployeeLogic
	{
		private readonly UserManager<IdentityUser> _userManager;
		private readonly ShiftPlannedLogic _shiftPlannedLogic;
		private readonly UserLogic _userLogic;
		private readonly EmployeeDataAccess _employeeDataAccess;
		private readonly IWebHostEnvironment _webHostEnvironment;

		public EmployeeLogic(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, IWebHostEnvironment webHostEnvironment = null)
		{
			_webHostEnvironment = webHostEnvironment;
			_userManager = userManager;
			_shiftPlannedLogic = new ShiftPlannedLogic();
			_userLogic = new UserLogic(userManager, roleManager);
			_employeeDataAccess = new EmployeeDataAccess();
		}

		public Employee GetEmployee(string employeeId)
		{
			Employee employee;

			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				employee = context.Employees
					.Include(e => e.Departments)
					.ThenInclude(e => e.Employee.Vacations)
					.First(e => e.Id == employeeId);
			}

			return employee;
		}

		public Employee GetEmployeeByUserId(string userId)
		{
			Employee employee;

			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				employee = context.Employees.Include(e => e.Departments).FirstOrDefault(e => e.UserId.Equals(userId));
			}

			return employee;
		}

		public List<Employee> GetAllEmployees()
		{
			List<Employee> employees;

			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				employees = context.Employees.ToList();
			}

			return employees;
		}

		public Employee CreateEmployee(Models.Employee employeeData, int branchId, bool cash, bool fresh, bool shelves,
			string userId = null)
		{
			Employee employee;
			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				employee = new Employee()
				{
					Id = Guid.NewGuid().ToString(),
					UserId = userId,
					FirstName = employeeData.FirstName,
					Infix = employeeData.Infix,
					LastName = employeeData.LastName,
					Birthdate = employeeData.Birthdate,
					PostalCode = employeeData.PostalCode,
					HouseNumber = employeeData.HouseNumber,
					PhoneNumber = employeeData.PhoneNumber,
					Email = employeeData.Email,
					EmploymentDate = employeeData.EmploymentDate,
					Scale = employeeData.Scale,
					Function = ctx.Functions.Find(employeeData.Function),
					BranchId = branchId,
					IsSick = false
				};

				employee.Departments = new List<DepartmentEmployees>();
				DepartmentEmployees newCashDesk = new DepartmentEmployees
				{
					DepartmentName = Helpers.Departments.CASH_DESK
				};
				DepartmentEmployees newShelves = new DepartmentEmployees
				{
					DepartmentName = Helpers.Departments.STOCKING
				};
				DepartmentEmployees newFresh = new DepartmentEmployees
				{
					DepartmentName = Helpers.Departments.FRESH
				};
				if (cash)
				{
					employee.Departments.Add(newCashDesk);
				}

				if (shelves)
				{
					employee.Departments.Add(newShelves);
				}

				if (fresh)
				{
					employee.Departments.Add(newFresh);
				}


				ctx.Employees.Add(employee);
				ctx.SaveChanges();
			}

			return employee;
		}

		public Employee CreateEmployeeWithUserAccount(Models.Employee employeeData, int branchId, bool cash, bool fresh,
			bool shelves)
		{
			IdentityUser user = _userLogic.CreateUser(employeeData.Email, employeeData.Password);
			if (user == null)
			{
				return null;
			}

			Employee employee = CreateEmployee(employeeData, branchId, cash, fresh, shelves, user.Id);
			if (employee == null)
			{
				return null;
			}

			_userLogic.AddUserToRole(user, employeeData.Function);

			return employee;
		}

		public void UpdateEmployee(string employeeId, Models.Employee employee, bool cash, bool shelves, bool fresh)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				Employee oldEmployee = context.Employees
					.Include(e => e.Departments).First(e => e.Id == employeeId);
				context.Entry(oldEmployee);
				oldEmployee.FirstName = employee.FirstName;
				oldEmployee.Infix = employee.Infix;
				oldEmployee.LastName = employee.LastName;
				oldEmployee.Birthdate = employee.Birthdate;
				oldEmployee.PostalCode = employee.PostalCode;
				oldEmployee.HouseNumber = employee.HouseNumber;
				oldEmployee.PhoneNumber = employee.PhoneNumber;
				oldEmployee.Email = employee.Email;
				oldEmployee.EmploymentDate = employee.EmploymentDate;
				oldEmployee.Scale = employee.Scale;
				oldEmployee.Function = context.Functions.Find(employee.Function);

				DepartmentEmployees newCashDesk = new DepartmentEmployees
				{
					DepartmentName = Helpers.Departments.CASH_DESK
				};
				DepartmentEmployees newShelves = new DepartmentEmployees
				{
					DepartmentName = Helpers.Departments.STOCKING
				};
				DepartmentEmployees newFresh = new DepartmentEmployees
				{
					DepartmentName = Helpers.Departments.FRESH
				};
				if (cash)
				{
					if (oldEmployee.Departments.FirstOrDefault(n =>
						n.DepartmentName.Equals(newCashDesk.DepartmentName)) == null)
					{
						oldEmployee.Departments.Add(newCashDesk);
					}
				}
				else
				{
					DepartmentEmployees department =
						oldEmployee.Departments.FirstOrDefault(n =>
							n.DepartmentName.Equals(newCashDesk.DepartmentName));
					if (department != null)
					{
						oldEmployee.Departments.Remove(department);
					}
				}

				if (shelves)
				{
					if (oldEmployee.Departments.FirstOrDefault(n =>
						n.DepartmentName.Equals(newShelves.DepartmentName)) == null)
					{
						oldEmployee.Departments.Add(newShelves);
					}
				}
				else
				{
					DepartmentEmployees department =
						oldEmployee.Departments.FirstOrDefault(n =>
							n.DepartmentName.Equals(newShelves.DepartmentName));
					if (department != null)
					{
						oldEmployee.Departments.Remove(department);
					}
				}

				if (fresh)
				{
					if (oldEmployee.Departments.FirstOrDefault(n =>
						n.DepartmentName.Equals(newFresh.DepartmentName)) == null)
					{
						oldEmployee.Departments.Add(newFresh);
					}
				}
				else
				{
					DepartmentEmployees department =
						oldEmployee.Departments.FirstOrDefault(n =>
							n.DepartmentName.Equals(newFresh.DepartmentName));
					if (department != null)
					{
						oldEmployee.Departments.Remove(department);
					}
				}


				context.Employees.Update(oldEmployee);
				context.SaveChanges();
			}
		}

		public void UpdateEmployeeIsSick(string employeeId)
		{
			using ApplicationDbContext context = new ContextFactory().CreateDbContext(null);
			Employee employee = context.Employees.FirstOrDefault(e => e.Id == employeeId);
			if (employee != null)
			{
				employee.IsSick = !employee.IsSick;
			}

			context.SaveChanges();
		}

		public void RegisterVacation(Vacation vacation)
		{
			using ApplicationDbContext context = new ContextFactory().CreateDbContext(null);
			context.Vacations.Add(vacation);
			context.SaveChanges();
		}

		public double GetTotalPlannedShiftHoursOnDay(string employeeId, DateTime day, bool publishedOnly)
		{
			double totalHours = 0;
			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				List<ShiftPlanned> shiftsPlanned = ctx.ShiftsPlanned.Where(s =>
						(s.IsPublished || !publishedOnly) &&
						s.EmployeeId == employeeId &&
						(s.Begin.Date.Equals(day.Date) || s.End.Date.Equals(day.Date)))
					.ToList();

				foreach (ShiftPlanned shift in shiftsPlanned)
				{
					totalHours += _shiftPlannedLogic.GetShiftPortionOnDate(shift, day);
				}
			}

			return totalHours;
		}

		public double GetSchoolHoursOnDay(string employeeId, DateTime day)
		{
			double schoolHoursOnDay;

			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				List<SchoolSchedule> schoolBlocks = ctx.SchoolSchedules
					.Where(s =>
						s.Start.Date.Equals(day.Date) &&
						s.EmployeeId == employeeId)
					.ToList();

				schoolHoursOnDay = schoolBlocks.Sum(s => s.End.Subtract(s.Start).TotalHours);
			}

			return schoolHoursOnDay;
		}

		public Employee GetEmployeeByUser(ClaimsPrincipal claimsPrincipal)
		{
			IdentityUser user = _userManager.FindByNameAsync(claimsPrincipal.Identity.Name).Result;
			Employee employee;
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				employee = context.Employees.FirstOrDefault(e => e.UserId == user.Id);
			}

			return employee;
		}

		public List<string> GetWeeksWithShiftsWorked(ClaimsPrincipal user)
		{
			Dictionary<string, List<ShiftWorked>> shifts = GetShifts<ShiftWorked>(user);
			return shifts.Keys.ToList();
		}

		public List<string> GetWeeksWithShiftsWorked(Dictionary<string, List<ShiftWorked>> shifts)
		{
			return shifts.Keys.ToList();
		}

		public ShiftWorked GetShiftWorkedOnDayByEmployee(string dayYear, string employeeId, string startTime)
		{
			int day = int.Parse(dayYear.Split("-")[0]);
			int year = int.Parse(dayYear.Split("-")[1]);
			TimeSpan startTimeSpan = TimeSpan.Parse(startTime);

			ShiftWorked shiftWorked;
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				shiftWorked = context.ShiftsWorked.First(s =>
					s.Begin.Day == day && s.Begin.Year == year && s.EmployeeId == employeeId &&
					s.Begin.TimeOfDay == startTimeSpan);
			}

			return shiftWorked;
		}

		public int GetBreakMinutesByWorkedHours(double totalMinutes)
		{
			int firstBreakAmount =
				Convert.ToInt32(Math.Floor((decimal) (totalMinutes / GLLContract.MINUTES_UNTIL_FIRST_BREAK)));
			int minutesOfBreak = GLLContract.FIRST_BREAK_MINUTES * firstBreakAmount;

			int secondBreakAmount =
				Convert.ToInt32(Math.Floor((decimal) (totalMinutes / GLLContract.MINUTES_UNTIL_SECOND_BREAK)));
			minutesOfBreak += GLLContract.SECOND_BREAK_MINUTES * secondBreakAmount;
			return minutesOfBreak;
		}

		public Dictionary<string, List<ShiftWorked>> GetShiftsAccepted()
		{
			Dictionary<string, List<ShiftWorked>> shifts = GetShifts<ShiftWorked>();
			Dictionary<string, List<ShiftWorked>> acceptedShifts = shifts;
			foreach (string key in shifts.Keys.ToList())
			{
				acceptedShifts[key] = shifts[key].Where(s => s.IsApproved).ToList();
				if (acceptedShifts[key].Count == 0 || acceptedShifts[key] == null)
				{
					acceptedShifts.Remove(key);
				}
			}

			return acceptedShifts;
		}

		public Dictionary<string, List<ShiftPlanned>> GetShiftsPublished()
		{
			Dictionary<string, List<ShiftPlanned>> shifts = GetShifts<ShiftPlanned>();
			Dictionary<string, List<ShiftPlanned>> acceptedShifts = shifts;
			foreach (string key in shifts.Keys.ToList())
			{
				acceptedShifts[key] = shifts[key].Where(s => s.IsPublished).ToList();
				if (acceptedShifts[key].Count == 0 || acceptedShifts[key] == null)
				{
					acceptedShifts.Remove(key);
				}
			}

			return acceptedShifts;
		}

		private Dictionary<string, List<T>> GetShifts<T>() where T : class, IShift
		{
			List<T> shifts;
			Dictionary<string, List<T>> shiftsPerWeek = new Dictionary<string, List<T>>();
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				shifts = context.Set<T>().Include(s => s.Employee).ToList();
				context.Dispose();
			}

			foreach (T shift in shifts)
			{
				string key = "";
				Calendar cal = CultureInfo.CurrentCulture.Calendar;
				int week = cal.GetWeekOfYear(shift.Begin, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
				if (shift.Begin.Year != DateTime.Now.Year)
				{
					key = $"{week.ToString()} - {shift.Begin.Year}";
				}
				else
				{
					key = week.ToString();
				}

				if (shiftsPerWeek.ContainsKey(key))
				{
					shiftsPerWeek[key].Add(shift);
				}
				else
				{
					shiftsPerWeek.Add(key, new List<T>());
					shiftsPerWeek[key].Add(shift);
				}
			}

			return shiftsPerWeek;
		}

		public Dictionary<string, List<T>> GetShifts<T>(ClaimsPrincipal user) where T : class, IShift
		{
			List<T> shifts;
			Dictionary<string, List<T>> shiftsPerWeek = new Dictionary<string, List<T>>();
			Employee employee = GetEmployeeByUser(user);
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				shifts = context.Set<T>().Where(t => t.EmployeeId == employee.Id).ToList();
				context.Dispose();
			}

			foreach (T shift in shifts)
			{
				string key = "";
				Calendar cal = CultureInfo.CurrentCulture.Calendar;
				int week = cal.GetWeekOfYear(shift.Begin, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
				if (shift.Begin.Year != DateTime.Now.Year)
				{
					key = $"{week.ToString()} - {shift.Begin.Year}";
				}
				else
				{
					key = week.ToString();
				}

				if (shiftsPerWeek.ContainsKey(key))
				{
					shiftsPerWeek[key].Add(shift);
				}
				else
				{
					shiftsPerWeek.Add(key, new List<T>());
					shiftsPerWeek[key].Add(shift);
				}
			}

			return shiftsPerWeek;
		}

		public void DeleteEmployeeByUserId(string userId)
		{
			_employeeDataAccess.DeleteEmployeeByUserId(userId);
		}


		public List<string> GetWeeksWithShiftsPlanned(Dictionary<string, List<ShiftPlanned>> shiftsPlanned)
		{
			return shiftsPlanned.Keys.ToList();
		}

		public bool UploadProfileImage(IFormFile file, IdentityUser user)
		{
			if (file == null)
				return false;

			if (file.Length > 4 * 1024 * 1024)
			{
				return false;
			}

			string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "images");
			string fileHead = user.Id;
			string fileName = fileHead + ".jpg";
			string filePath = Path.Combine(uploadDir, fileName);

			using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
			{
				try
				{
					file.CopyTo(fileStream);
				}
				catch (Exception)
				{
					return false;
				}
			}

			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				context.Employees.FirstOrDefault(x => x.UserId == user.Id).Avatar = fileHead;
				context.SaveChanges();
			}

			return true;
		}

		public string GetProfileImage(IdentityUser user)
		{
			string employeeId = GetEmployeeByUserId(user.Id).Id;
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				return context.Employees.FirstOrDefault(x => x.Id == employeeId).Avatar;
			}
		}
	}
}
