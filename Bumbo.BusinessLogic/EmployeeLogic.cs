using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Bumbo.Web.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace Bumbo.BusinessLogic
{
    public class EmployeeLogic
    {
	    private UserManager<IdentityUser> _userManager;
	    private CalendarLogic _calendarLogic;

	    public EmployeeLogic(UserManager<IdentityUser> userManager)
	    {
		    _userManager = userManager;
		    _calendarLogic = new CalendarLogic();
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

        public bool CreateEmployeeAndUser(EmployeeUserViewModel employeeUserViewModel, ClaimsPrincipal currentUser)
        {
	        IdentityUser user = new IdentityUser
	        {
		        UserName = employeeUserViewModel.Email,
		        Email = employeeUserViewModel.Email,
		        EmailConfirmed = true
	        };

	        IdentityResult result = _userManager.CreateAsync(user, employeeUserViewModel.Password).Result;

	        if (result.Succeeded)
	        {
		        if (employeeUserViewModel.Function == Constants.MANAGER_ROLE)
		        {
			        _userManager.AddToRoleAsync(user, Constants.MANAGER_ROLE).Wait();
		        }
		        else
		        {
			        _userManager.AddToRoleAsync(user, Constants.EMPLOYEE_ROLE).Wait();
		        }

		        using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
		        {
			        EmployeeQueries queries = new EmployeeQueries();
			        Employee employee = new Employee()
			        {
				        Id = Guid.NewGuid().ToString(),
				        UserId = user.Id,
				        FirstName = employeeUserViewModel.FirstName,
				        Infix = employeeUserViewModel.Infix,
				        LastName = employeeUserViewModel.LastName,
				        Birthdate = employeeUserViewModel.BirthDate,
				        PostalCode = employeeUserViewModel.PostalCode,
				        HouseNumber = employeeUserViewModel.HouseNumber,
				        PhoneNumber = employeeUserViewModel.PhoneNumber,
				        Email = employeeUserViewModel.Email,
				        EmploymentDate = employeeUserViewModel.EmploymentDate,
				        Scale = employeeUserViewModel.Scale,
				        Function = context.Functions.Find(employeeUserViewModel.Function),
				        Branch = queries
					        .GetByUserIdWithBranch(_userManager.FindByNameAsync(currentUser.Identity.Name).Result.Id,
						        context).Branch,
				        IsSick = false
			        };

			        context.Employees.Add(employee);
			        context.SaveChanges();
			        context.Dispose();
		        }

		        return true;
	        }

	        return false;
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
	        Dictionary<string, List<ShiftWorked>> shifts = ShiftsWorkedByEmployee(user);
	        return shifts.Keys.ToList();
        }

        public List<string> GetWeeksWithShiftsWorked(Dictionary<string, List<ShiftWorked>> shifts) => shifts.Keys.ToList();

	        public Dictionary<string, List<ShiftWorked>> ShiftsWorkedByEmployee(ClaimsPrincipal user)
        {
	        List<ShiftWorked> shiftsWorked;
	        Dictionary<string, List<ShiftWorked>> shiftsWorkedPerWeek = new Dictionary<string, List<ShiftWorked>>();
	        Employee employee = GetEmployeeByUser(user);
	        using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
	        {
		        shiftsWorked = context.ShiftsWorked.Where(s => s.EmployeeId == employee.Id).ToList();
		        context.Dispose();
	        }

	        foreach (ShiftWorked shiftWorked in shiftsWorked)
	        {
		        string key = "";
		        int week = _calendarLogic.GetWeekOfYear(shiftWorked.Begin);
		        if (shiftWorked.Begin.Year != DateTime.Now.Year)
		        {
			        key = $"{week.ToString()} - {shiftWorked.Begin.Year}";
		        }
		        else
		        {
			        key = week.ToString();
		        }

		        if (shiftsWorkedPerWeek.ContainsKey(key))
		        {
			        shiftsWorkedPerWeek[key].Add(shiftWorked);
		        }
		        else
		        {
			        shiftsWorkedPerWeek.Add(key, new List<ShiftWorked>());
			        shiftsWorkedPerWeek[key].Add(shiftWorked);
		        }
	        }

	        return shiftsWorkedPerWeek;
        }
    }
}
