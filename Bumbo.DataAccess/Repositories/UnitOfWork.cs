using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Repositories.Interfaces;

namespace Bumbo.DataAccess.Repositories
{
	public class UnitOfWork : IUnitOfWork
	{
		public ApplicationDbContext Db { get; }

		public INormRepository Norms { get; }

		public UnitOfWork(ApplicationDbContext db)
		{
			Db = db;

			Norms = new NormRepository(Db);
		}

		public int Execute()
		{
			return Db.SaveChanges();
		}

		public void Dispose()
		{
			Db.Dispose();
		}
	}
}
