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
        public List<Availability> GetAvailabilitiesForDay(DateTime dateTime, int branchId)
        {
            List<Availability> availabilities;

            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                availabilities = context.Availability
                    .Where(a =>
	                    a.Start.Date == dateTime.Date &&
	                    a.Employee.BranchId == branchId)
                    .Include(a => a.Employee)
                    .ToList();
            }

            return availabilities;
        }
    }
}
