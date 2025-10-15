using System.Reflection.Metadata;

namespace EmedicineBack.Models
{
    public class Response
    {

        public int StatusCode { get; set; }
        public int StatusMessage { get; set; }

        public List<User> listUsers { get; set; }

        public User user { get; set; }

        public List<Medicines>  listediciens { get; set; }
        public Medicines medicine {  get; set; }

    }
}
