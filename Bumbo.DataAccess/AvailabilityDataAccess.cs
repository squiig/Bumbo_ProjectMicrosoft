using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess
{
    public class AvailabilityDataAccess
    {
        public List<Availability> GetAvailabilitiesForDay(DateTime dateTime, IdentityUser identityUser)
        {
            List<Availability> availabilities;
            Employee employee =
	            new EmployeeQueries().GetByUserIdWithBranch(identityUser.Id,
		            new ContextFactory().CreateDbContext(null));
            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                availabilities = context.Availability
                    .Where(a => a.Start.Date == dateTime.Date)
                    .Where(a => a.Employee.BranchId == employee.BranchId)
                    .Include(a => a.Employee)
                    .ToList();
            }

            return availabilities;
        }
    }
}
