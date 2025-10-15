using System.ComponentModel.DataAnnotations;

namespace Clinicanagement.Models
{
    public class Doctors
    {
        [Key]
        public int Doc_Id { get; set; }
        [Required]
        public string Doc_name { get; set; }
        public string Doc_Mobile { get; set; }
        public string Doc_Email { get; set; }
        public string Doc_Address { get; set;}
        public string Doc_pass { get; set;}
    }
}
