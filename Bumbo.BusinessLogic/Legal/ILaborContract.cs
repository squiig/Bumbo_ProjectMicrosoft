using System;
using System.Collections.Generic;
using System.Text;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Legal
{
	public interface ILaborContract : IConditionsAgreement
	{
		decimal GetNormalizedShiftPayoutPercentage(IShift shift);

		double GetShiftHoursMinusBreaks(IShift shift);
	}
}
