using System.ComponentModel.DataAnnotations;

namespace Sharia_Association.Models
{
    public class Donate
    {
        [Key]
        public int Dont_Id { get; set; }
        [Required]
        public string Dont_Name {  get; set; }
        
        public string Dont_Address { get; set; }
        public string Dont_Phone { get; set; }
        public DateTime Dont_Date { get; set;}

    }
}
