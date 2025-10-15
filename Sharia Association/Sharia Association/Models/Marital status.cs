using System.ComponentModel.DataAnnotations;

namespace Sharia_Association.Models
{
    public class Marital_status
    {
        [Key]
        public int MST_Id { get; set; }
        [Required]
        public string  MST_Name { get; set;}
    }
}
