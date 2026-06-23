using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess
{
    public class AvailabilityDataAccess : DataAccess
    {
        public List<Availability> GetAvailabilitiesByDay(DateTime dateTime, int branchId)
        {
            List<Availability> availabilities;

            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                availabilities = context.Availability
                    .Where(a =>
	                    a.Start.Date == dateTime.Date &&
	                    a.Employee.BranchId == branchId)
                    .Include(a => a.Employee)
                    .ThenInclude(a => a.Departments)
                    .ToList();
            }

            return availabilities;
        }
	}
}
