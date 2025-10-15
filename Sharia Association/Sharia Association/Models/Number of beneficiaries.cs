using System.ComponentModel.DataAnnotations;

namespace Sharia_Association.Models
{
    public class Number_of_beneficiaries
    {
        [Key]
        public int Number_of_Id { get; set; }
        [Required]
        public string Number_of_Name { get; set; }
    }
}
