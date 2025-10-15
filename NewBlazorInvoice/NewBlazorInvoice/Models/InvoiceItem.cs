namespace NewBlazorInvoice.Models
{
    public class InvoiceItem
    {
        public int Id { get; set; }
        public int  InvoiceId { get; set; }
        public Invoice invoice { get; set; }
        public int ItemId { get; set; }
        public Item item { get; set; }
        public int Quantity { get; set; }
        public int SalePrice { get; set; }
        public int Total
        { 
        get
            {
                return Quantity * SalePrice;
            }
                }
    }
}
