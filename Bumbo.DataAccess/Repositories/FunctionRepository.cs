using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess.Repositories
{
    public class FunctionRepository : EFCoreRepository<Function>, IFunctionRepository
    {
        private ApplicationDbContext BumboContext { get; }
        
        public FunctionRepository(ApplicationDbContext ctx) : base(ctx)
        {
            BumboContext = ctx;
        }

        public Function Get(string function) => base.Get(function);

        public List<Function> GetAllFunctions() => BumboContext.Functions.ToList();
    }
}