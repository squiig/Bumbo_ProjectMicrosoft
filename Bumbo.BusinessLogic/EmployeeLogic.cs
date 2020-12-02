using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic
{
    public class EmployeeLogic
    {
	    public Employee GetEmployee(string id)
		{
			Employee employee;

			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				employee = context.Employees.Find(id);
			}

			return employee;
		}
	    public Employee GetEmployeeByUserId(string userId)
	    {
		    Employee employee;

		    using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
		    {
			    employee = context.Employees.FirstOrDefault(e => e.UserId.Equals(userId));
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

		public void EditEmployee(Bumbo.Web.ViewModels.EmployeeViewModel employeeViewModel)
		{

			throw new NotImplementedException();
		}
	}
}
