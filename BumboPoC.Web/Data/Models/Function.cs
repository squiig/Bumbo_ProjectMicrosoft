using System.ComponentModel.DataAnnotations;

namespace BumboPoC.Web.Data.Models
{
    public class Function
    {
        [Key]
        [MaxLength(45)]
        public string Name { get; set; }
    }
}