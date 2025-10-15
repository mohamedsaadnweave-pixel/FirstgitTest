using System.ComponentModel.DataAnnotations;

namespace Sharia_Association.Models
{
    public class Donors
    {
        [Key]
        public int Donr_Id { get; set; }
        [Required]
        public string Donr_Name { get; set; }

    }
}
