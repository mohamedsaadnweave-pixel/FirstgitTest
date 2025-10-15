namespace TestCategory.Data.Models
{
    public class Category
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public CategoryType TypeId { get; set; }
    }
}
