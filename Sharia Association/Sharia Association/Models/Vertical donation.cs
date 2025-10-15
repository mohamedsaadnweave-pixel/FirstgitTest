using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;

namespace Sharia_Association.Models
{
    public class Vertical_donation
    {
        [Key]
        public int VDont_ID { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
