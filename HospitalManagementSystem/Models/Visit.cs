using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class Visit
    {
        [Key]
        public int VisitId { get; set; }

        [ForeignKey("Appointment")]
        public int AppointmentId { get; set; }

        public virtual Appointment Appointment { get; set; }

        // Other properties...
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public string Notes { get; set; }
        public string Diagnosis { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual Doctor Doctor { get; set; }
        public virtual Patient Patient { get; set; }
        public virtual ICollection<Prescription> Prescriptions { get; set; }
        public virtual ICollection<Invoice> Invoices { get; set; } // Many-to-one
    }
}
