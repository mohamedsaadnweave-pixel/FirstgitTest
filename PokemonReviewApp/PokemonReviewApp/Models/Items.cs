using System.ComponentModel.DataAnnotations;

namespace PokemonReviewApp.Models
{
    public class Items
    {
        [Key]
        public int ItemID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int price { get; set; }
        public ICollection<Category> Categories { get; set; }  
    }
}
