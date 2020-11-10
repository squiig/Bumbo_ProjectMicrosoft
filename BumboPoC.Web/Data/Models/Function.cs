using System.ComponentModel.DataAnnotations;

namespace Bumbo.Web.Data.Models
{
    public class Function : IDataModel
	{
        [Key]
        [StringLength(45)]
        public string Name { get; set; }
    }
}
