using System.ComponentModel.DataAnnotations;

namespace RelationShip.Model
{
    public class Suplaier
    {
        [Key]
        public int Sup_Id { get; set; }
        public string Sup_Name { get; set; }
        public string Sup_Description { get; set;}
        public string Sup_Address {  get; set; }
        public string Sup_Phone { get; set;}
        public string Sup_Commercialregister { get; set;}
        public List<Items> Items { get; set; }
    }
}
