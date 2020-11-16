using System.Collections.Generic;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories;

namespace Bumbo.BusinessLogic
{
    public class EmployeeLogic
    {
        public List<Employee> GetAllEmployees()
        {
            List<Employee> employees;

            using (UnitOfWork unit = new UnitOfWork(new ContextFactory().CreateDbContext(null)))
            {
                employees = unit.Employees.GetAll();
            }

            return employees;
        }
    }
}