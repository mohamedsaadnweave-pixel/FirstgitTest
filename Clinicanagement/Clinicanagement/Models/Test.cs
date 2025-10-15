using System.ComponentModel.DataAnnotations;

namespace Clinicanagement.Models
{
    public class Test
    {
        [Key]
        public int Test_Id { get; set; }
        [Required]
        public string Test_Name { get; set; }
        public string Test_Desc { get; set; }
        public string Test_Type { get; set; }
        public decimal Test_Cost { get; set; }
    }
}
