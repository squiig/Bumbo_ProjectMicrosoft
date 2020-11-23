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
	    public EmployeeLogic(UserManager<IdentityUser> userManager)
	    {
		    _userManager = userManager;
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
    }
}
