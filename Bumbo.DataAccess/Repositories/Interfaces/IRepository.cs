using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Models;

namespace Bumbo.DataAccess.Repositories.Interfaces
{
	public interface IRepository<TEntity> where TEntity : class, IDataModel
	{
		TEntity Add(TEntity entity);
		List<TEntity> AddRange(List<TEntity> entities);

		bool Remove(params object[] key);
		bool Remove(TEntity entity);
		bool RemoveRange(List<TEntity> entities);

		TEntity Get(params object[] key);
	}
}
