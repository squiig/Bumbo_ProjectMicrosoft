using System;
using System.Collections.Generic;
using System.Linq;
using Bumbo.DataAccess.Models;

namespace Bumbo.Web.ViewModels
{
    public class ScheduleViewModel
    {
        public Dictionary<string, int> Weeks { get; set; }


        public void AddWeeks(List<string> weeksAndYear)
        {
            Weeks = new Dictionary<string, int>();
            foreach (string temp in weeksAndYear)
            {
                string year = temp.Substring(2);
                string week = temp.Substring(0, 2);

                Weeks[week] = int.Parse(year);
            }
            

        }
    }
}
