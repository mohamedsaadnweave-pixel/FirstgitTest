using System.ComponentModel.DataAnnotations;

namespace Sharia_Association.Models
{
    public class Priority
    {
        [Key]
        public int Prio_Id { get; set; }
        [Required]
        public string Prio_Name { get; set; }
    }
}
