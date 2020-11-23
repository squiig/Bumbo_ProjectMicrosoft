using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace Bumbo.DataAccess
{
    public class AvailabilityDataAcces
    {
        public List<Availability> GetAvailabilitiesForDay(DateTime dateTime)
        {
            List<Availability> availabilities;
            using (ApplicationDbContext context = new ContextFactory().CreateDbContext(null))
            {
                availabilities = context.Availability
                    .Where(a => a.Start.Date == dateTime.Date)
                    .Include(a => a.Employee)
                    .ToList();
            }

            return availabilities;
        }
    }
}
