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

		protected EFCoreRepository(ApplicationDbContext ctx)
		{
			Context = ctx;
		}

		public TEntity Get(params object[] key)
		{
			return Context.Set<TEntity>().Find(key);
		}

		public TEntity Add(TEntity entity)
		{
			if (entity == null)
				throw new ArgumentNullException();

			EntityEntry<TEntity> entry = Context.Set<TEntity>().Add(entity);

			if (entry.State != EntityState.Added)
			{
				return null;
			}

			return entry.Entity;
		}

		public List<TEntity> AddRange(List<TEntity> entities)
		{
			if (entities == null)
				throw new ArgumentNullException();

			foreach (TEntity entity in entities)
			{
				TEntity entry = Add(entity);
				if (entry == null)
				{
					return null;
				}
			}

			return entities;
		}

		public bool Remove(params object[] key)
		{
			TEntity entity = Get(key);

			if (entity == null)
				throw new NullReferenceException($"Entry with key {key} does not exist!");

			EntityEntry<TEntity> entry = Context.Set<TEntity>().Remove(entity);

			return entry.State == EntityState.Deleted;
		}

		public bool Remove(TEntity entity)
		{
			if (entity == null)
				throw new ArgumentNullException();

			DbSet<TEntity> dbset = Context.Set<TEntity>();
			if (!dbset.Contains(entity))
				throw new NullReferenceException($"Can't remove entry that does not exist!");

			EntityEntry<TEntity> entry = dbset.Remove(entity);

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
