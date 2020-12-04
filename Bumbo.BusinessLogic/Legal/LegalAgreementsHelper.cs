using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal
{
	public class LegalAgreementsHelper
	{
		public List<WorkingConditionBreach> ValidateShift(IShift shift, IConditionsAgreement agreement)
		{
			return agreement.Conditions
				.Select(condition => condition.Validate(shift))
				.Where(breach => breach != null)
				.ToList();
		}
	}
}
