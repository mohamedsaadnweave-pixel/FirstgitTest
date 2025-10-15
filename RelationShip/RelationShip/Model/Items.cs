using System.ComponentModel.DataAnnotations;

namespace RelationShip.Model
{
    public class Items
    {
        [Key]
        public int Item_Id { get; set; }
        public string Item_Name { get; set; }
        public int Item_Type { get; set; }
        public DateTime? Item_Date { get; set; } = DateTime.Now;
        public decimal Item_Price { get; set; }
        public List<Invoices> Invoices { get; set; }
        public int? stk_id { get; set; }
        public Stock Stock { get; set; }
        public int? Sup_Id { get; set; }

        public Suplaier Suplaier { get; set; }
    }
}
