using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess.Repositories
{
    public class EmployeeRepository : EFCoreRepository<Employee>, IEmployeeRepository
    {
        private ApplicationDbContext BumboContext { get; }
        
        public EmployeeRepository(ApplicationDbContext ctx) : base(ctx)
        {
            BumboContext = ctx;
        }

        public Employee Get(string id) => base.Get(id);
        public Employee GetFirst() => base.GetFirst();
        public List<Employee> GetAll() => BumboContext.Employees.ToList();
        public Employee GetByUserIdWithBranch(string id) => BumboContext.Employees.Where(e => e.UserId == id).Include(e => e.Branch).FirstOrDefault();
    }
}