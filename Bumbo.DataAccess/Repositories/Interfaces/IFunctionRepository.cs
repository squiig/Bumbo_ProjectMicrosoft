using System.Collections.Generic;
using Bumbo.DataAccess.Models;

namespace Bumbo.DataAccess.Repositories.Interfaces
{
    public interface IFunctionRepository : IRepository<Function>
    {
        List<Function> GetAllFunctions();
    }
}