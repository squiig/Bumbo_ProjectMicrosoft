using System.ComponentModel.DataAnnotations;

namespace Bumbo.Web.Data.Models
{
    public class Function
    {
        [Key]
        [MaxLength(45)]
        public string Name { get; set; }
    }
}