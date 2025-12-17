using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class AuditLog
    {
        [Key] // <-- This marks LogId as the primary key
        public int LogId { get; set; }
        public string UserId { get; set; }
        public string Action { get; set; }
        public string Entity { get; set; }
        public int? EntityId { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
