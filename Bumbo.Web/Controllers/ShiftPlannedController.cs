using Bumbo.BusinessLogic;
using Bumbo.BusinessLogic.Helpers;
using Bumbo.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Bumbo.Web.Controllers
{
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

	        string returnRedirect = "/rooster/" + detailsViewModel.Week.ToString() + "/" + detailsViewModel.Year.ToString() +
	                                "/" + detailsViewModel.CurrentDay;
	        return Redirect(returnRedirect);
        }
    }
}
