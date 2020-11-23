using System;

namespace Bumbo.DataAccess
{
	public abstract class DataAccess
	{
		//This method can be used in other DataAccess classes to prevent redundancy with the try/catch
		public bool SaveDbChanges(ApplicationDbContext applicationDbContext)
		{
			try
			{
				applicationDbContext.SaveChanges();
			}
			catch (Exception e)
			{
				return false;
			}

			return true;
		}
	}
}
