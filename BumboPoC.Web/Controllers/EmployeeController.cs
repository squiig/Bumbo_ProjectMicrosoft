using System;
using System.Collections.Generic;
using Bumbo.BusinessLogic;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories;
using Bumbo.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bumbo.Web.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeLogic _employeeLogic;
        private readonly FunctionLogic _functionLogic;
        private readonly UserManager<IdentityUser> _userManager;

        public EmployeeController(UserManager<IdentityUser> userManager)
        {
            _employeeLogic = new EmployeeLogic();
            _functionLogic = new FunctionLogic();
            _userManager = userManager;
        }

        [Authorize(Roles = Constants.MANAGER_ROLE)]
        public IActionResult Index()
        {
            List<Employee> employees = _employeeLogic.GetAllEmployees();
            return View(employees);
        }

        [Authorize(Roles = Constants.MANAGER_ROLE)]
        public IActionResult Create()
        {
            List<Function> functions = _functionLogic.GetAllFunctions();
            EmployeeUserViewModel model = new EmployeeUserViewModel();
            foreach (Function function in functions)
            {
                SelectListItem item = new SelectListItem {Value = function.Name, Text = function.Name};
                model.Functions.Add(item);
            }
            return View(model);
        }

        [HttpPost, ActionName("Create")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = Constants.MANAGER_ROLE)]
        public IActionResult CreateEmployee(EmployeeUserViewModel employeeUserViewModel)
        {
            if (ModelState.IsValid && employeeUserViewModel.Password == employeeUserViewModel.VerifyPassword)
            {
                if (_userManager.FindByEmailAsync(employeeUserViewModel.Email).Result != null)
                {
                    ViewData["error"] = "Een account bestaat al met dit emailadres";
                    return View(employeeUserViewModel);
                }

                IdentityUser user = new IdentityUser
                {
                    UserName = employeeUserViewModel.Email,
                    Email = employeeUserViewModel.Email,
                    EmailConfirmed = true
                };

                var result = _userManager.CreateAsync(user, employeeUserViewModel.Password).Result;

                if (result.Succeeded)
                {
                    if (employeeUserViewModel.Function == "Manager")
                    {
                        _userManager.AddToRoleAsync(user, Constants.MANAGER_ROLE).Wait();
                    }
                    else
                    {
                        _userManager.AddToRoleAsync(user, Constants.EMPLOYEE_ROLE).Wait();
                    }

                    using (UnitOfWork unit = new UnitOfWork(new ContextFactory().CreateDbContext(null)))
                    {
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
                            Function = unit.Functions.Get(employeeUserViewModel.Function),
                            Branch = unit.Employees.GetByUserIdWithBranch(_userManager.FindByNameAsync(User.Identity.Name).Result.Id).Branch,
                            IsSick = false
                        };

                        unit.Employees.Add(employee);
                        unit.Execute();
                        unit.Dispose();
                    }
                }
                
                return RedirectToAction("Index");
            }
            
            List<Function> functions = _functionLogic.GetAllFunctions();
            foreach (Function function in functions)
            {
                SelectListItem item = new SelectListItem {Value = function.Name, Text = function.Name};
                employeeUserViewModel.Functions.Add(item);
            }
            
            return View(employeeUserViewModel);
        }
    }
}