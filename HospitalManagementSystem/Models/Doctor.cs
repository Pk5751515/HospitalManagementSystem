using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        [Key, ForeignKey("User")]
        public string UserId { get; set; } // Use UserId as both PK and FK

        public virtual ApplicationUser User { get; set; }

        public int SpecialtyId { get; set; }
        public string Qualifications { get; set; }
        public decimal ConsultationFee { get; set; }

        public virtual Specialty Specialty { get; set; }
        public virtual ICollection<Schedule> Schedules { get; set; }
        public virtual ICollection<Appointment> Appointments { get; set; }
        public virtual ICollection<Visit> Visits { get; set; }
    }

}
