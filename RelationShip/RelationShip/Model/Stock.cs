using System.ComponentModel.DataAnnotations;

namespace RelationShip.Model
{
    public class Stock
    {
        [Key]
        public int Stk_Id { get; set; }
        public string Stock_Type { get; set;}
        public DateTime CreatedDate { get; set; }
        //public List<Items> Items { get; set; }
        // Navigation: One Stock has many Items
        public ICollection<Items> Items { get; set; }
    }
}
