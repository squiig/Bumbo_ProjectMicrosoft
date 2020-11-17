using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Repositories.Interfaces;

namespace Bumbo.DataAccess.Repositories
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly ApplicationDbContext _context;

		public INormRepository Norms { get; }
		public IForecastRepository Forecasts { get; }

		public UnitOfWork(ApplicationDbContext context)
		{
			_context = context;

			Norms = new NormRepository(_context);
			Forecasts = new ForecastRepository(_context);
		}

		public int Execute()
		{
			return _context.SaveChanges();
		}

		public void Dispose()
		{
			_context.Dispose();
		}
	}
}
