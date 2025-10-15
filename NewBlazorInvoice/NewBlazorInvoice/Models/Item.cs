using System.ComponentModel.DataAnnotations;

namespace NewBlazorInvoice.Models
{
    public class Item
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        [Required ,Range(1,1000)]
        public int PurchasePrice { get; set; }
        [Required ,Range(1,1000)]
        public int SalePrice { get; set;}
        public int Quantity { get; set; }
    }
}
