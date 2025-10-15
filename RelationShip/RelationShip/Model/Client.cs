using System.ComponentModel.DataAnnotations.Schema;

namespace RelationShip.Model
{
    public class Client
    {
        public int Cli_Id { get; set; }
        public string Cli_Name { get; set; }
        public string Cli_Address { get; set; }
        public string Cli_Phone { get; set; }
        public Invoices Invoices {  get; set; }
       
    }
}
