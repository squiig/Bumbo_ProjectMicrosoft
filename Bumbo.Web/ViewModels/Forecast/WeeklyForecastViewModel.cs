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
		public List<List<string>> _norms { get; set; }
		public List<List<DateTime>> _openingHours { get; set; }

		public WeeklyForecastViewModel()
		{
			weekForecast = new List<ForecastViewModel>();
			_forecastLogic = new ForecastLogic();
			_calendarLogic = new CalendarLogic();
			SetNormsAndOpeningHours();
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

		public void populateCopy(int week, int year)
		{
			int i = 0;
			foreach (DateTime weekday in _calendarLogic.GetDaysOfWeek(_week, _year))
			{
				ForecastViewModel temp = new ForecastViewModel();
				temp.BranchId = _branchID;
				temp.Date = _calendarLogic.GetDaysOfWeek(week, year)[i];
				temp.populate(_forecastLogic);
				temp.Date = weekday;
				weekForecast.Add(temp);
				i++;
			}

		}

		public string getMonth()
		{
			return _calendarLogic.GetWeekMonthYear(_calendarLogic.GetDateTimeFromWeekNumber(_week, _year))[_branchID].ToString();
		}

		public void updateForecasts(int id, bool saving)
		{
			foreach (ForecastViewModel f in weekForecast)
			{
				if((saving && f.EstimatedHoursKassa == 0) || !saving)
				{
					f.EstimatedHoursKassa = _forecastLogic.CalculateHours("kassa", id, f.CustomersExpected);
				}
				if ((saving && f.MinPeopleNeededKassa == 0) || !saving)
				{
					f.MinPeopleNeededKassa = _forecastLogic.CalculateEmployees(f.EstimatedHoursKassa);
				}
				if ((saving && f.EstimatedHoursVakkenvullen == 0) || !saving)
				{
					f.EstimatedHoursVakkenvullen = _forecastLogic.CalculateHours("vakkenvullen", id, f.ColiExpected);
				}
				if ((saving && f.MinPeopleNeededVakkenvullen == 0) || !saving)
				{
					f.MinPeopleNeededVakkenvullen = _forecastLogic.CalculateEmployees(f.EstimatedHoursVakkenvullen);
				}
				if ((saving && f.EstimatedHoursVers == 0) || !saving)
				{
					f.EstimatedHoursVers = _forecastLogic.CalculateHours("vers", id, f.CustomersExpected);
				}
				if ((saving && f.MinPeopleNeededVers == 0) || !saving)
				{
					f.MinPeopleNeededVers = _forecastLogic.CalculateEmployees(f.EstimatedHoursVers);
				}
			}
		}

		public void SetNormsAndOpeningHours()
		{
			(_norms, _openingHours) = _forecastLogic.GetNormsAndOpeningHours(_branchID);
		}

		public List<DateTime> GetPastForecastWeeks()
		{
			return _forecastLogic.GetPastForecastWeeks(_branchID, _calendarLogic.GetDateTimeFromWeekNumber(_week, _year));
		}
	}
}
