using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess.Repositories.Interfaces
{
	public interface IRepository<TEntity> where TEntity : class, IDataModel
	{
		DbSet<TEntity> DbSet { get; }
	}
}
