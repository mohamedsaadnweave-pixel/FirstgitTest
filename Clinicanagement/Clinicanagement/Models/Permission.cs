using System.ComponentModel.DataAnnotations;

namespace Clinicanagement.Models
{
    public class Permission
    {
        [Key]
        public int Per_Id { get; set; }
        [Required]
        public string Per_Name { get; set; }
        public string Per_Module { get; set; }
    }
}
