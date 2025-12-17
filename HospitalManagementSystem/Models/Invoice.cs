using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }

        [ForeignKey("Visit")]
        public int VisitId { get; set; } // Required foreign key

        public virtual Visit Visit { get; set; }

        // Other properties...
        public int PatientId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public DateTime IssuedAt { get; set; }

        public virtual Patient Patient { get; set; }
        public virtual ICollection<Payment> Payments { get; set; }
    }
}
