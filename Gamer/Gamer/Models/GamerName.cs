using System.ComponentModel.DataAnnotations;

namespace Gamer.Models
{
    public class GamerName
    {
        [Key]
        public int GNId { get; set; }
        public string GNName { get; set; }
    }
}
