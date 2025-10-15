using System.ComponentModel.DataAnnotations;

namespace TekitSystem.Models
{
    public class Ticet
    {
        [Key]
        public int Id { get; set; }
        public string Titel { get; set; }
        public string Description { get; set; }

        public TicketStatus Status { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
        public string CreatedBy { get; set; }
        public string AssignedTo { get; set; }
        public PriorityLevel Priority { get; set; }
    }
        public enum TicketStatus
{
    Open,
    InProgress,
    Resolved,
    Closed
}
public enum PriorityLevel
 {
    Low,
    Medium, 
    High,
    Critical
 }
}
