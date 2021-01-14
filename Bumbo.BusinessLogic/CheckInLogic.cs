using Bumbo.DataAccess.Models;
using Bumbo.DataAccess;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Security.Claims;

namespace Bumbo.BusinessLogic
{
	public class CheckInLogic
	{
		private EmployeeLogic _employeeLogic;

		public CheckInLogic(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
		{
			_employeeLogic = new EmployeeLogic(userManager, roleManager);
		}
		#region Read
		public KeyValuePair<DateTime, bool> GetLastCheckIn(ClaimsPrincipal user)
		{
			Employee currentEmployee = _employeeLogic.GetEmployeeByUser(user);
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				CheckIn lastCheckIn = context.CheckIns.Where(c => c.EmployeeId == currentEmployee.Id).OrderByDescending(c => c.In).FirstOrDefault();
				if (lastCheckIn == null || lastCheckIn.Out.HasValue)
				{
					return new KeyValuePair<DateTime, bool>(new DateTime(), false);
				}
				else
				{
					return new KeyValuePair<DateTime, bool>(lastCheckIn.In, true);
				}
			}
		}
		#endregion

		#region Create
		public void CheckIn(ClaimsPrincipal user, DateTime checkIn)
		{
			Employee currentEmployee = _employeeLogic.GetEmployeeByUser(user);
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				context.CheckIns.Add(new CheckIn() { In = checkIn, EmployeeId = currentEmployee.Id });
				context.SaveChanges();
			}
		}
		#endregion

		#region Update
		public void CheckOut(ClaimsPrincipal user, DateTime checkOut, Department department)
		{
			Employee currentEmployee = _employeeLogic.GetEmployeeByUser(user);
			using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
			{
				CheckIn lastCheckIn = context.CheckIns.Where(c => c.EmployeeId == currentEmployee.Id).OrderByDescending(c => c.In).FirstOrDefault();
				if (!lastCheckIn.Out.HasValue)
				{
					lastCheckIn.Out = checkOut;
				}
				context.ShiftsWorked.Add(new ShiftWorked() { Begin = lastCheckIn.In, End = lastCheckIn.Out.Value, EmployeeId = lastCheckIn.EmployeeId, IsApproved = false, DepartmentName = department.Name});
				context.CheckIns.Update(lastCheckIn);
				context.SaveChanges();
			}
		}
		#endregion
	}
}
