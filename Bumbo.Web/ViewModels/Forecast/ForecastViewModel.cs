using Bumbo.BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.ViewModels.Forecast
{
	public class ForecastViewModel
	{
		public DateTime Date { get; set; }
		public int BranchId { get; set; }
		private int _customersExpected;
		public int CustomersExpected {
			get { return _customersExpected; }
			set { if (value < 0) _customersExpected = 0; else _customersExpected = value; }
		}
		private int _coliExpected;
		public int ColiExpected {
			get { return _coliExpected; }
			set { if (value < 0) _coliExpected = 0; else _coliExpected = value; }
		}
		public float EstimatedHoursVers { get; set; }
		public float EstimatedHoursVakkenvullen { get; set; }
		public float EstimatedHoursKassa { get; set; }

		public int MinPeopleNeededVers { get; set; }
		public int MinPeopleNeededVakkenvullen { get; set; }
		public int MinPeopleNeededKassa { get; set; }

		

		public void populate(ForecastLogic forecastLogic)
		{
			List<DataAccess.Models.Forecast> temp = forecastLogic.GetForecastByBranchAndDate(BranchId, Date);
			if (!temp.Any())
			{
				CustomersExpected = 0;
				ColiExpected = 0;
				EstimatedHoursVers = 0;
				EstimatedHoursVakkenvullen = 0;
				EstimatedHoursKassa = 0;
				MinPeopleNeededVers = 0;
				MinPeopleNeededVakkenvullen = 0;
				MinPeopleNeededKassa = 0;
			}
			else
			{
				CustomersExpected = temp[0].CustomersExpected.HasValue ? temp[0].CustomersExpected.Value : 0;
				ColiExpected = temp[0].ColiExpected.HasValue ? temp[0].ColiExpected.Value : 0;
				EstimatedHoursVers = temp.Where(n => n.DepartmentName.ToLower().Equals("vers")).Select(n => n.EstimatedHours).FirstOrDefault();
				EstimatedHoursVakkenvullen = temp.Where(n => n.DepartmentName.ToLower().Equals("vakkenvullen")).Select(n => n.EstimatedHours).FirstOrDefault();
				EstimatedHoursKassa = temp.Where(n => n.DepartmentName.ToLower().Equals("kassa")).Select(n => n.EstimatedHours).FirstOrDefault();
				MinPeopleNeededVers = forecastLogic.CalculateEmployees(EstimatedHoursVers);
				MinPeopleNeededVakkenvullen = forecastLogic.CalculateEmployees(EstimatedHoursVakkenvullen);
				MinPeopleNeededKassa = forecastLogic.CalculateEmployees(EstimatedHoursKassa);
			}
		}
	}
}
