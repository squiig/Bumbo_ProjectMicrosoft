using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Permissions;

namespace BumboPoC.Web.Data.Models
{
    public class Vacation
    {
        [Key]
        public Employee EmployeeId { get; set; }
        
        [Key]
        public DateTime Start { get; set; }

        [Key]
        public DateTime End { get; set; }
    }
}