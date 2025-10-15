using System.ComponentModel.DataAnnotations;

namespace TestCategory.Data.Models
{
    public class CategoryType
    {
        [Key]
        public int TypeId { get; set; }
        public string TypeName { get; set; }
    }
}
