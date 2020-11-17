using System.Collections.Generic;
using Bumbo.BusinessLogic;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Bumbo.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bumbo.Web.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeLogic _employeeLogic;
        private readonly FunctionLogic _functionLogic;

        public EmployeeController()
        {
            _employeeLogic = new EmployeeLogic();
            _functionLogic = new FunctionLogic();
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

        // [HttpPost, ActionName("Create")]
        // [ValidateAntiForgeryToken]
        // [Authorize(Roles = Constants.MANAGER_ROLE)]
        // public IActionResult CreateEmployee()
        // {
        //     
        // }
    }
}