using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Permissions;

namespace Bumbo.DataAccess.Models
{
    public class Vacation : IDataModel
	{
		[Key]
		[StringLength(50)]
		public string EmployeeId { get; set; }

	    [Key]
        public DateTime Start { get; set; }

        [Key]
        public DateTime End { get; set; }

		[NotMapped]
        public Employee Employee { get; set; }
    }
}
