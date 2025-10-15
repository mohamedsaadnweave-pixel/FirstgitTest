namespace Invoices.Models
{
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SerialNumber { get; set; }
        public EquipmentType Type { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal PurchasePrice { get; set; }
        public string Location { get; set; }
        public EquipmentStatus Status { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
    }
    public enum EquipmentType
    {
        Computer,
        Machinery,
        Vehicle,
        Tool,
        Other
    }

    public enum EquipmentStatus
    {
        Available,
        InUse,
        Maintenance,
        Retired
    }
}
