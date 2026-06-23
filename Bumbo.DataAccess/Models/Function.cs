using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Bumbo.DataAccess.Models
{
    public class Function : IDataModel
	{
        [Key]
        [StringLength(45)]
        public string Name { get; set; }

		public IEnumerable<Employee> Employees { get; set; }
    }
}
