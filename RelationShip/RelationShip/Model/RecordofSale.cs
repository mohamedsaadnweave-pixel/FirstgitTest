namespace RelationShip.Model
{
    public class RecordofSale
    {
        public int RecordofSaleID { get; set; }
        public DateTime DateSold { get; set; }
        public decimal Price { get; set; }
        public string CarlicensePlate {  get; set; }
        public Car Car { get; set; }
        
    }
}
