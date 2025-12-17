using Microsoft.AspNet.Identity.EntityFramework;

namespace HospitalManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Navigation properties
        public virtual Patient Patient { get; set; }
        public virtual Doctor Doctor { get; set; }
    }
}
