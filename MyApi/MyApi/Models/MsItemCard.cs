using System.ComponentModel.DataAnnotations;

namespace MyApi.Models
{
    public class MsItemCard
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }

    }
}
