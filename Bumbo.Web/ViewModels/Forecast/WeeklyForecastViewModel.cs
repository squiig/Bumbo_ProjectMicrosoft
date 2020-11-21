using Bumbo.BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.ViewModels.Forecast
{
	public class WeeklyForecastViewModel
	{
		public List<ForecastViewModel> weekForecast { get; set; }
		public ForecastLogic _forecastLogic { get; set; }
		public CalendarLogic _calendarLogic { get; set; }
		public int _week { get; set; }
		public int _year { get; set; }
		public int _branchID { get; set; }

		public WeeklyForecastViewModel()
		{
			weekForecast = new List<ForecastViewModel>();
			_forecastLogic = new ForecastLogic();
			_calendarLogic = new CalendarLogic();
			_week = _calendarLogic.GetWeekOfYear(DateTime.Now);
			_year = DateTime.Now.Year;
		}

		public void populate()
		{
			foreach (DateTime weekday in _calendarLogic.GetDaysOfWeek(_week, _year))
			{
				ForecastViewModel temp = new ForecastViewModel();
				temp.BranchId = _branchID;
				temp.Date = weekday;
				temp.populate(_forecastLogic);
				weekForecast.Add(temp);
			}

		}

		public string getMonth()
		{
			return _calendarLogic.GetWeekMonthYear(_calendarLogic.GetDateTimeFromWeekNumber(_week, _year))[1].ToString();
		}

		public void updateForecasts(int id)
		{
			foreach (ForecastViewModel f in weekForecast)
			{
				f.EstimatedHoursKassa = _forecastLogic.CalculateHours("kassa", id, f.CustomersExpected);
				f.MinPeopleNeededKassa = _forecastLogic.CalculateEmployees(f.EstimatedHoursKassa);
				f.EstimatedHoursVakkenvullen = _forecastLogic.CalculateHours("vakkenvullen", id, f.ColiExpected);
				f.MinPeopleNeededVakkenvullen = _forecastLogic.CalculateEmployees(f.EstimatedHoursVakkenvullen);
				f.EstimatedHoursVers = _forecastLogic.CalculateHours("vers", id, f.CustomersExpected);
				f.MinPeopleNeededVers = _forecastLogic.CalculateEmployees(f.EstimatedHoursVers);
			}
		}
	}
}
