using System;
using System.Collections.Generic;
using Bumbo.BusinessLogic;
using Bumbo.BusinessLogic.Helpers;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Bumbo.Web.Helpers;
using Bumbo.Web.ViewModels;
using Bumbo.Web.ViewModels.Schedule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Departments = Bumbo.BusinessLogic.Helpers.Departments;
using Roles = Bumbo.BusinessLogic.Helpers.Roles;

namespace Bumbo.Web.Controllers
{
	[Authorize(Roles = Roles.MANAGER)]
	public class ShiftPlannedController : Controller
	{
		private ShiftPlannedLogic _shiftPlannedLogic;

		public ShiftPlannedController(UserManager<IdentityUser> userManager)
		{
			_shiftPlannedLogic = new ShiftPlannedLogic();
		}

		public IActionResult Create(ScheduleDetailsViewModel detailsViewModel)
		{
			//vers
			if (detailsViewModel.ShiftForFresh.BeginTime != detailsViewModel.ShiftForFresh.EndTime)
			{
				detailsViewModel.ShiftForFresh.DepartmentName = "vers";
				if (!_shiftPlannedLogic.CreateShift(detailsViewModel.ShiftForFresh, detailsViewModel.Day))
				{
					TempData["DbError"] = ViewErrors.DATABASE_SAVE_ERROR;
				}
			}

			if (detailsViewModel.ShiftForShelves.BeginTime != detailsViewModel.ShiftForShelves.EndTime)
			{
				detailsViewModel.ShiftForShelves.DepartmentName = "vakkenvullen";
				if (!_shiftPlannedLogic.CreateShift(detailsViewModel.ShiftForShelves, detailsViewModel.Day))
				{
					TempData["DbError"] = ViewErrors.DATABASE_SAVE_ERROR;
				}
			}

			if (detailsViewModel.ShiftForCashDesk.BeginTime != detailsViewModel.ShiftForCashDesk.EndTime)
			{
				detailsViewModel.ShiftForCashDesk.DepartmentName = "kassa";
				if (!_shiftPlannedLogic.CreateShift(detailsViewModel.ShiftForCashDesk, detailsViewModel.Day))
				{
					TempData["DbError"] = ViewErrors.DATABASE_SAVE_ERROR;
				}
			}

			string returnRedirect = "/rooster/" + detailsViewModel.Week.ToString() + "/" +
			                        detailsViewModel.Year.ToString() +
			                        "/" + detailsViewModel.CurrentDay;
			return Redirect(returnRedirect);
		}

		[HttpPost]
		public IActionResult Edit()
		{
			DateTime begin = DateTimeHelper.StringToDateTime(Request.Form["begin"]);
			DateTime shiftBegin = DateTimeHelper.StringToDateTime(Request.Form["shift.Begin"]);
			DateTime end = DateTimeHelper.StringToDateTime(Request.Form["end"]);
			DateTime shiftEnd = DateTimeHelper.StringToDateTime(Request.Form["shift.End"]);

			string employeeId = Request.Form["shift.EmployeeId"];
			string departmentName = Request.Form["shift.DepartmentName"];
			string newDepartment = Request.Form["department"];
			string dayNum = Request.Form["CurrentDay"];
			string returnRedirect = "/rooster/" + Request.Form["Week"] + "/" + Request.Form["Year"] + "/" + dayNum;
			if (!returnRedirect.Contains("//"))
			{
				if (employeeId == null || departmentName == null || dayNum == null ||
				    begin.ToString() == "1-1-0001 00:00:00" || shiftBegin.ToString() == "1-1-0001 00:00:00" ||
				    end.ToString() == "1-1-0001 00:00:00" || shiftEnd.ToString() == "1-1-0001 00:00:00")
				{
					TempData["error"] = ViewErrors.FORM_VAL_WENT_WRONG;
					string redirect = "/rooster/" + Request.Form["Week"] + "/" + Request.Form["Year"] + "/" + dayNum;
					return Redirect(redirect);
				}

				ShiftPlanned shiftPlanned = new ShiftPlanned
				{
					Begin = shiftBegin,
					End = shiftEnd,
					EmployeeId = employeeId,
					DepartmentName = departmentName
				};
				if (!_shiftPlannedLogic.EditShift(shiftPlanned, begin, end, newDepartment))
				{
					TempData["DbError"] = ViewErrors.DATABASE_SAVE_ERROR;
				}

				return Redirect(returnRedirect);
			}

			return Redirect("/rooster");
		}

		public IActionResult Delete()
		{
			DateTime shiftBegin = DateTimeHelper.StringToDateTime(Request.Form["shift.Begin"]);
			DateTime shiftEnd = DateTimeHelper.StringToDateTime(Request.Form["shift.End"]);
			string employeeId = Request.Form["shift.EmployeeId"];
			string departmentName = Request.Form["shift.DepartmentName"];
			string dayNum = Request.Form["CurrentDay"];

			string returnRedirect = "/rooster/" + Request.Form["Week"] + "/" + Request.Form["Year"] + "/" + dayNum;
			if (!returnRedirect.Contains("//"))
			{
				if (employeeId == null || departmentName == null || dayNum == null
				    || shiftBegin.ToString() == "1-1-0001 00:00:00"
				    || shiftEnd.ToString() == "1-1-0001 00:00:00")
				{
					TempData["error"] = ViewErrors.SOMETHING_WENT_WRONG;
					string redirect = "/rooster/" + Request.Form["Week"] + "/" + Request.Form["Year"] + "/" + dayNum;
					return Redirect(redirect);
				}

				ShiftPlanned shiftPlanned = new ShiftPlanned
				{
					Begin = shiftBegin,
					End = shiftEnd,
					EmployeeId = employeeId,
					DepartmentName = departmentName
				};

				if (!_shiftPlannedLogic.DeleteShift(shiftPlanned))
				{
					TempData["DbError"] = ViewErrors.DATABASE_SAVE_ERROR;
				}

				return Redirect(returnRedirect);
			}

			return Redirect("/rooster");
		}
	}
}
