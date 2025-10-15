using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RelationShip.Model
{
    public class Invoices
    {
        [Key]
        public int Invoice_Id { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string Createdaby { get; set; }
        public string Quantity { get; set; }
        public decimal TotalSell { get; set; }
        public int Item_Id { get; set; }
        [ForeignKey("Item_Id")]
        public Items Items { get; set; } 
        public int? Cli_Id {  get; set; }
        [ForeignKey("Cli_Id")]
        public Client Client { get; set; }
    }
}
