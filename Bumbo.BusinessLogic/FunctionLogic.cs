using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic
{
    public class FunctionLogic
    {
        public List<Function> GetAllFunctions()
        {
            List<Function> functions;

            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                functions = context.Functions.ToList();
            }

            return functions;
        }
    }
}
