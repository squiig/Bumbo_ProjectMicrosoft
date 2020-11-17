using System.Collections.Generic;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories;

namespace Bumbo.BusinessLogic
{
    public class FunctionLogic
    {
        public List<Function> GetAllFunctions()
        {
            List<Function> functions;

            using (UnitOfWork uow = new UnitOfWork(new ContextFactory().CreateDbContext(null)))
            {
                functions = uow.Functions.GetAllFunctions();
            }

            return functions;
        }
    }
}