namespace RelationShip.Model
{
    public class Car
    {
        public int CarID { get; set; }
        public string LicensePlate { get; set; }
        public string Make { get; set; }
        public string Models { get; set; }
        public List<RecordofSale> SaleHestroy { get; set; }
    }
}
