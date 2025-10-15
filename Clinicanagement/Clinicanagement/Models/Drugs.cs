using System.ComponentModel.DataAnnotations;

namespace Clinicanagement.Models
{
    public class Drugs
    {
        [Key]
        public int Drug_Id { get; set; }
        [Required]
        public string Drug_Name { get; set; }

    }
}
