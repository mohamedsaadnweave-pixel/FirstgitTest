using System.ComponentModel.DataAnnotations;

namespace Clinicanagement.Models
{
    public class Patient
    {
        [Key]
        public int Pat_Id { get; set; }
        [Required]
        public string Pat_Name { get; set; }
        [Required]
        public string Pat_CID { get; set;}
        public string Pat_Mobile { get; set; }
        public string Pat_Address { get; set; }
        public string Pat_Emal { get; set;}

    }
}
