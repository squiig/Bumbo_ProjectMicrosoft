using System;
using System.Collections.Generic;
using System.Text;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw
{
	public class GLLContract : ILaborContract
	{
		public ICollection<IWorkingCondition> Conditions { get; }

		public GLLContract()
		{
			Conditions = new List<IWorkingCondition>()
			{
				new ShiftLengthCondition()
			};
		}
	}
}
