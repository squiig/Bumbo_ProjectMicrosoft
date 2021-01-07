using System.Collections.Generic;
using Bumbo.DataAccess.Models;

namespace Bumbo.BusinessLogic.Models
{
	public class ShiftWorkedHourlySurcharge
	{
		public ShiftWorked ShiftWorked { get; set; }
		public Dictionary<string, double> SurchargeAmountOfHours { get; set; } = new Dictionary<string, double>();
	}
}
