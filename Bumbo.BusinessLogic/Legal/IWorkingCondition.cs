using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal
{
	public interface IWorkingCondition
	{
		public ICollection<WorkingConditionBreach> Validate(IShift shift);
	}
}
