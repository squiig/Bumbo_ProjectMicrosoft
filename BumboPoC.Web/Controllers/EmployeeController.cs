using System.Collections.Generic;
using Bumbo.BusinessLogic;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bumbo.Web.Controllers
{
    public class EmployeeController : Controller
    {
        private EmployeeLogic _employeeLogic;

        public EmployeeController()
        {
            _employeeLogic = new EmployeeLogic();
        }
        
        public IActionResult Index()
        {
            List<Employee> employees = _employeeLogic.GetAllEmployees();
            return View(employees);
        }
    }
}