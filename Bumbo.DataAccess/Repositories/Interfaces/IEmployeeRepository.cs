using System.Collections.Generic;
using Bumbo.DataAccess.Models;

namespace Bumbo.DataAccess.Repositories.Interfaces
{
    public interface IEmployeeRepository : IRepository<Employee>
    {
        Employee GetFirst();
        List<Employee> GetAll();
        Employee GetByUserIdWithBranch(string id);
    }
}