using System.ComponentModel.DataAnnotations;

namespace Sharia_Association.Models
{
    public class Members_Employee
    {
        [Key]
        public int Emp_Id { get; set; }
        [Required]
        public string Emp_Name { get; set;}
        public string Emp_Phone { get; set;}
        public int Emp_Age { get; set;}
        public string Emp_Address { get; set;}
        public DateTime CreatedDat { get; set;}
        public Boolean Emp_Status { get; set;}
    }
}
