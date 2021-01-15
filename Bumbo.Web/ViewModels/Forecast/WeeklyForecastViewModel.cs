using Bumbo.BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bumbo.Web.ViewModels.Forecast
{
	public class WeeklyForecastViewModel
	{
		public ForecastLogic ForecastLogic;
		public CalendarLogic CalendarLogic;

		public List<ForecastViewModel> WeekForecast { get; set; }
		public int Week { get; set; }
		public int Year { get; set; }
		public int BranchId { get; set; }
		public List<List<string>> Norms { get; set; }
		public List<List<DateTime>> OpeningHours { get; set; }

		public WeeklyForecastViewModel()
		{
			WeekForecast = new List<ForecastViewModel>();
			ForecastLogic = new ForecastLogic();
			CalendarLogic = new CalendarLogic();
			SetNormsAndOpeningHours();
		}

		public void Populate()
		{
			foreach (DateTime weekday in CalendarLogic.GetDaysOfWeek(Week, Year))
			{
				ForecastViewModel temp = new ForecastViewModel();
				temp.BranchId = BranchId;
				temp.Date = weekday;
				temp.Populate(ForecastLogic);
				WeekForecast.Add(temp);
			}

		}

		public void PopulateCopy(int week, int year)
		{
			int i = 0;
			foreach (DateTime weekday in CalendarLogic.GetDaysOfWeek(Week, Year))
			{
				ForecastViewModel temp = new ForecastViewModel();
				temp.BranchId = BranchId;
				temp.Date = CalendarLogic.GetDaysOfWeek(week, year)[i];
				temp.Populate(ForecastLogic);
				temp.Date = weekday;
				WeekForecast.Add(temp);
				i++;
			}

		}

		public string GetMonth()
		{
			//issue 98
			//return CalendarLogic.GetWeekMonthYear(CalendarLogic.GetFirstDayOfWeek(Week, Year))[BranchId].ToString();
			return CalendarLogic.GetWeekMonthYear(CalendarLogic.GetFirstDayOfWeek(Week, Year)).Last().ToString();
		}

		public void UpdateForecasts(int id, bool saving)
		{
			foreach (ForecastViewModel f in WeekForecast)
			{
				if((saving && f.EstimatedHoursKassa == 0) || !saving)
				{
					f.EstimatedHoursKassa = ForecastLogic.CalculateHours("kassa", id, f.CustomersExpected);
				}
				if ((saving && f.MinPeopleNeededKassa == 0) || !saving)
				{
					f.MinPeopleNeededKassa = ForecastLogic.CalculateEmployees(f.EstimatedHoursKassa);
				}
				if ((saving && f.EstimatedHoursVakkenvullen == 0) || !saving)
				{
					f.EstimatedHoursVakkenvullen = ForecastLogic.CalculateHours("vakkenvullen", id, f.ColiExpected);
				}
				if ((saving && f.MinPeopleNeededVakkenvullen == 0) || !saving)
				{
					f.MinPeopleNeededVakkenvullen = ForecastLogic.CalculateEmployees(f.EstimatedHoursVakkenvullen);
				}
				if ((saving && f.EstimatedHoursVers == 0) || !saving)
				{
					f.EstimatedHoursVers = ForecastLogic.CalculateHours("vers", id, f.CustomersExpected);
				}
				if ((saving && f.MinPeopleNeededVers == 0) || !saving)
				{
					f.MinPeopleNeededVers = ForecastLogic.CalculateEmployees(f.EstimatedHoursVers);
				}
			}
		}

		public void SetNormsAndOpeningHours()
		{
			(Norms, OpeningHours) = ForecastLogic.GetNormsAndOpeningHours(BranchId);
		}

		public List<DateTime> GetPastForecastWeeks()
		{
			return ForecastLogic.GetPastForecastWeeks(BranchId, CalendarLogic.GetFirstDayOfWeek(Week, Year));
		}
	}
}
