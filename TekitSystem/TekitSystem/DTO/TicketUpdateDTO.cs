using TekitSystem.Models;

namespace TekitSystem.DTO
{
    public class TicketUpdateDTO
    {
        public string Titel { get; set; }
        public string Description { get; set; } 
        public TicketStatus status { get; set; }
        public string AssignedTo { get; set; }
        public PriorityLevel priority {  get; set; }

    }
}
