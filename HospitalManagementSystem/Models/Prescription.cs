namespace HospitalManagementSystem.Models
{
    public class Prescription
    {
        public int PrescriptionId { get; set; }
        public int VisitId { get; set; }
        public string MedicationList { get; set; }
        public string Instructions { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual Visit Visit { get; set; }
    }

}
