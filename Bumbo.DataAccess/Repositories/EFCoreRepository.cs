using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Bumbo.DataAccess.Models;
using Bumbo.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Bumbo.DataAccess.Repositories
{
	public abstract class EFCoreRepository<TEntity> : IRepository<TEntity> where TEntity : class, IDataModel
	{
		protected readonly ApplicationDbContext Context;

		public DbSet<TEntity> DbSet { get; }

		protected EFCoreRepository(ApplicationDbContext ctx)
		{
			Context = ctx;
			DbSet = Context.Set<TEntity>();
		}

		public List<TEntity> AddRange(List<TEntity> entities)
		{
			if (entities == null)
				throw new ArgumentNullException();

			foreach (TEntity entity in entities)
			{
				EntityEntry<TEntity> entry = DbSet.Add(entity);
				if (entry == null)
				{
					return null;
				}
			}

			return entities;
		}

		public bool Remove(params object[] key)
		{
			TEntity entity = DbSet.Find(key);

			if (entity == null)
				throw new NullReferenceException($"Entry with key {key} does not exist!");

			EntityEntry<TEntity> entry = DbSet.Remove(entity);

			return entry.State == EntityState.Deleted;
		}

		public bool RemoveRange(List<TEntity> entities)
		{
			if (entities == null)
				throw new ArgumentNullException();

			foreach (TEntity entity in entities)
			{
				if (!Remove(entity))
				{
					return false;
				}
			}

			return true;
		}
	}
}
