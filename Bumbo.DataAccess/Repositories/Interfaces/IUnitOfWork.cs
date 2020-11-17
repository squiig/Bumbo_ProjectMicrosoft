using System;
using System.Collections.Generic;
using System.Text;

namespace Bumbo.DataAccess.Repositories.Interfaces
{
	public interface IUnitOfWork : IDisposable
	{
		INormRepository Norms { get; }
		IForecastRepository Forecasts { get; }

		int Execute();
	}
}
