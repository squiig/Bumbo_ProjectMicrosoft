using System;
using Bumbo.BusinessLogic;
using Bumbo.BusinessLogic.Helpers;
using Bumbo.DataAccess.Models;
using Bumbo.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Bumbo.Web.Controllers
{
	//TODO: add authentication to whole controller. Only manager can access this
	public class ShiftPlannedController : Controller
	{
		private ShiftPlannedLogic _shiftPlannedLogic;

		public ShiftPlannedController()
		{
			_shiftPlannedLogic = new ShiftPlannedLogic();
		}

		public IActionResult Create(ScheduleDetailsViewModel detailsViewModel)
		{
			//vers
			if (detailsViewModel.ShiftForFresh.BeginTime != detailsViewModel.ShiftForFresh.EndTime)
			{
				detailsViewModel.ShiftForFresh.DepartmentName = "vers";
				_shiftPlannedLogic.CreateShift(detailsViewModel.ShiftForFresh, detailsViewModel.Day);
			}

			if (detailsViewModel.ShiftForShelves.BeginTime != detailsViewModel.ShiftForShelves.EndTime)
			{
				detailsViewModel.ShiftForShelves.DepartmentName = "vakkenvullen";
				_shiftPlannedLogic.CreateShift(detailsViewModel.ShiftForShelves, detailsViewModel.Day);
			}

			if (detailsViewModel.ShiftForCashDesk.BeginTime != detailsViewModel.ShiftForCashDesk.EndTime)
			{
				detailsViewModel.ShiftForCashDesk.DepartmentName = "kassa";
				_shiftPlannedLogic.CreateShift(detailsViewModel.ShiftForCashDesk, detailsViewModel.Day);
			}

			string returnRedirect = "/rooster/" + detailsViewModel.Week.ToString() + "/" +
			                        detailsViewModel.Year.ToString() +
			                        "/" + detailsViewModel.CurrentDay;
			return Redirect(returnRedirect);
		}

		[HttpPost]
		public IActionResult Edit()
		{
			//TODO: check form values
			//TODO: Date tryParse
			DateTime begin = DateTime.Parse(Request.Form["begin"]);
			DateTime shiftBegin = DateTime.Parse(Request.Form["shift.Begin"]);
			DateTime end = DateTime.Parse(Request.Form["end"]);
			DateTime shiftEnd = DateTime.Parse(Request.Form["shift.End"]);
			string employeeId = Request.Form["shift.EmployeeId"];
			string departmentName = Request.Form["shift.DepartmentName"];
			string dayNum = Request.Form["CurrentDay"];
			ShiftPlanned shiftPlanned = new ShiftPlanned
			{
				Begin = shiftBegin,
				End = shiftEnd,
				EmployeeId = employeeId,
				DepartmentName = departmentName

			};
			_shiftPlannedLogic.EditShift(shiftPlanned, begin, end);

			string returnRedirect = "/rooster/" + Request.Form["Week"] + "/" + Request.Form["Year"] + "/" + dayNum;
			return Redirect(returnRedirect);
		}

		public IActionResult Delete()
		{
			//TODO: check on values
			DateTime shiftBegin = DateTime.Parse(Request.Form["shift.Begin"]);
			DateTime shiftEnd = DateTime.Parse(Request.Form["shift.End"]);
			string employeeId = Request.Form["shift.EmployeeId"];
			string departmentName = Request.Form["shift.DepartmentName"];
			string dayNum = Request.Form["CurrentDay"];
			ShiftPlanned shiftPlanned = new ShiftPlanned
			{
				Begin = shiftBegin,
				End = shiftEnd,
				EmployeeId = employeeId,
				DepartmentName = departmentName
			};

			_shiftPlannedLogic.DeleteShift(shiftPlanned);

			string returnRedirect = "/rooster/" + Request.Form["Week"] + "/" + Request.Form["Year"] + "/" + dayNum;
			return Redirect(returnRedirect);
		}
	}
}
