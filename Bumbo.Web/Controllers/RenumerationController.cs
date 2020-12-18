using System;
using System.Collections.Generic;
using Bumbo.BusinessLogic;
using Bumbo.DataAccess.Models;
using Bumbo.Web.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Bumbo.Web.Controllers
{
	public class RenumerationController : Controller
	{
		private CalendarLogic _calendarLogic;
		private EmployeeLogic _employeeLogic;
		private RenumerationLogic _renumerationLogic;

		public RenumerationController(UserManager<IdentityUser> userManager)
		{
			_employeeLogic = new EmployeeLogic(userManager);
			_calendarLogic = new CalendarLogic();
			_renumerationLogic = new RenumerationLogic();
		}

		public ActionResult Index([FromQuery] string week)
		{
			if (week == null)
			{
				week = _calendarLogic.GetIso8601WeekOfYear(DateTime.Now).ToString();
			}

			Dictionary<string, List<ShiftWorked>> shiftsWorked = _employeeLogic.GetShiftsAccepted();
			Dictionary<string, List<ShiftPlanned>> shiftsPlanned = _employeeLogic.GetShiftsPublished();
			List<string> weeks = _employeeLogic.GetWeeksWithShiftsWorked(shiftsWorked);
			RenumerationViewModel viewModel = new RenumerationViewModel()
			{
				ShowShiftsOfWeek = week,
				ShiftsWorked = shiftsWorked,
				ShiftWeeks = weeks,
				ShiftsPlanned = shiftsPlanned
			};

			viewModel.CalculateValues();
			return View(viewModel);
		}

		public IActionResult GetExcel([FromQuery] string week)
		{
			Dictionary<string, List<ShiftWorked>> shiftsWorked = _employeeLogic.GetShiftsAccepted();
			byte[] content = _renumerationLogic.ShiftsToExcel(shiftsWorked[week], week);
			return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
				$"verloningweek{week}.xlsx");
		}
	}
}
