using TekitSystem.Models;

namespace TekitSystem.DTO
{
    public class TicketCreateDto
    {
        public string Titel { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public PriorityLevel Priority {  get; set; }
    }
}
