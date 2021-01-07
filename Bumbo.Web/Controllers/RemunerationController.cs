using System;
using System.Collections.Generic;
using Bumbo.BusinessLogic;
using Bumbo.BusinessLogic.Legal.GeneralLaborLaw;
using Bumbo.BusinessLogic.Models;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Bumbo.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Bumbo.Web.Controllers
{
	[Authorize(Roles = Roles.MANAGER)]
	public class RemunerationController : Controller
	{
		private CalendarLogic _calendarLogic;
		private EmployeeLogic _employeeLogic;
		private RemunerationLogic _renumerationLogic;
		private UserManager<IdentityUser> _userManager;
		private RoleManager<IdentityRole> _roleManager;

		public RemunerationController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
		{
			_roleManager = roleManager;
			_employeeLogic = new EmployeeLogic(userManager, _roleManager);
			_calendarLogic = new CalendarLogic();
			_renumerationLogic = new RemunerationLogic();
			_userManager = userManager;
		}

		public ActionResult Index([FromQuery] string week)
		{
			if (week == null)
			{
				week = _calendarLogic.GetIso8601WeekOfYear(DateTime.Now).ToString();
			}

			GLLContract gllContract = new GLLContract(_userManager, _roleManager);

			Dictionary<string, List<ShiftWorked>> shiftsWorked = _employeeLogic.GetShiftsAccepted();
			Dictionary<string, List<ShiftPlanned>> shiftsPlanned = _employeeLogic.GetShiftsPublished();
			List<string> weeks = _employeeLogic.GetWeeksWithShiftsWorked(shiftsWorked);

			if (shiftsWorked.Count == 0) return RedirectToAction("Index", "Home");

			List<ShiftWorkedHourlySurcharge>
				shiftWorkedHourlySurcharges = gllContract.GetHourlySurcharges(shiftsWorked[week]);

			RemunerationViewModel viewModel = new RemunerationViewModel()
			{
				ShowShiftsOfWeek = week,
				ShiftsWorked = shiftsWorked,
				ShiftWeeks = weeks,
				ShiftsPlanned = shiftsPlanned,
				ShiftWorkedHourlySurcharges = shiftWorkedHourlySurcharges
			};

			viewModel.CalculateValues();
			return View(viewModel);
		}

		public IActionResult GetExcel([FromQuery] string week)
		{
			GLLContract gllContract = new GLLContract(_userManager, _roleManager);

			Dictionary<string, List<ShiftWorked>> shiftsWorked = _employeeLogic.GetShiftsAccepted();

			if (shiftsWorked.Count > 0)
			{
				List<ShiftWorkedHourlySurcharge>
					shiftWorkedHourlySurcharges = gllContract.GetHourlySurcharges(shiftsWorked[week]);

				byte[] content =
					_renumerationLogic.ShiftsToExcel(shiftsWorked[week], week, shiftWorkedHourlySurcharges);
				return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
					$"verloningweek{week}.xlsx");
			}

			return Index(week);
		}
	}
}
