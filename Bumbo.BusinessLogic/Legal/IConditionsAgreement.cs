using System;
using System.Collections.Generic;
using System.Text;

namespace Bumbo.BusinessLogic.Legal
{
	public interface IConditionsAgreement
	{
		ICollection<IWorkingCondition> Conditions { get; }
	}
}
