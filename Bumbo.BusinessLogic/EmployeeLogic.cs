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

		public void UpdateEmployee(string employeeId, Bumbo.BusinessLogic.Models.Employee employee)
		{
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				Employee oldEmployee = context.Employees.Find(employeeId);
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
				context.Employees.Update(oldEmployee);
				context.SaveChanges();
			}
		}
	}
}
