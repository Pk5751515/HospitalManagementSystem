using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Payment
    {
        [Key] // <-- This marks PaymentId as the primary key
        public int PaymentId { get; set; }
        public int InvoiceId { get; set; }
        public string Method { get; set; }
        public decimal Amount { get; set; }
        public string TransactionRef { get; set; }
        public DateTime PaidAt { get; set; }

        public virtual Invoice Invoice { get; set; }
    }
}
