using System.ComponentModel.DataAnnotations;

namespace Sharia_Association.Models
{
    public class Charity
    {
        [Key]
        public int Char_Id { get; set; }
        [Required]
        public string Char_Name { get; set;}
        public string Char_Description { get; set;}
        public string Char_Address { get; set;}
        public string Char_Phone { get; set;}
        public DateTime CreatedDate { get; set; }
        public string CreatedBy {  get; set; }
        [Required]
        public string Bankaccountnumber { get; set;}
        public string Char_Budget { get; set;}
        public string Char_Status { get; set;}
        public string Char_Note { get; set;}

    }
}
