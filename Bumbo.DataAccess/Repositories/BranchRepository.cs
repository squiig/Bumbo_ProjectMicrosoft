using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess.Repositories
{
    public class BranchRepository : EFCoreRepository<Branch>, IBranchRepository
    {
        private ApplicationDbContext BumboContext { get; }
        
        public BranchRepository(ApplicationDbContext ctx) : base(ctx)
        {
            BumboContext = ctx;
        }

        public Branch Get(int id) => base.Get(id);
    }
}