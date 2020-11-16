using Bumbo.DataAccess.Models;

namespace Bumbo.DataAccess.Repositories.Interfaces
{
    public interface IEmployeeRepository : IRepository<Employee>
    {
        Employee GetFirst();
    }
}