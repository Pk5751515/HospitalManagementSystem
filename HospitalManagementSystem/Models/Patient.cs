using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class Patient
    {


        [Key, ForeignKey("User")]
        public string UserId { get; set; } // Use UserId as both PK and FK

        public virtual ApplicationUser User { get; set; }

        public int PatientId { get; set; } // Remove [Key] from here
        public string NationalId { get; set; }
        public DateTime DOB { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string EmergencyContact { get; set; }

    }
}
