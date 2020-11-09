using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Permissions;

namespace Bumbo.Web.Data.Models
{
    public class Vacation
    {

        // [Key]
        // public int EmployeeId { get; set; }
        //TODO: als een error uncomment boven
        [Key]
        public Employee Employee { get; set; }

        [Key]
        public DateTime Start { get; set; }

        [Key]
        public DateTime End { get; set; }
        

    }
}
