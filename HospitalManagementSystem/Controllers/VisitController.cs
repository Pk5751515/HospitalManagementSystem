using HospitalManagementSystem.Models;
using Microsoft.AspNet.Identity;
using System.Data.Entity;
using System.Web.Mvc;

namespace HospitalManagementSystem.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class VisitController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Visit
        public ActionResult Index()
        {
            var userId = User.Identity.GetUserId();
            var doctor = db.Doctors.FirstOrDefault(d => d.UserId == userId);
            if (doctor == null)
            {
                return RedirectToAction("Create", "Doctor");
            }

            var visits = db.Visits
                .Where(v => v.DoctorId == doctor.DoctorId)
                .Include(v => v.Appointment)
                .Include(v => v.Doctor)
                .Include(v => v.Patient)
                .OrderByDescending(v => v.CreatedAt)
                .ToList();

            return View(visits);
        }

        // GET: Visit/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Visit visit = db.Visits.Find(id);
            if (visit == null)
            {
                return HttpNotFound();
            }
            return View(visit);
        }

        // GET: Visit/Create/5 (AppointmentId)
        public ActionResult Create(int appointmentId)
        {
            var appointment = db.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .FirstOrDefault(a => a.AppointmentId == appointmentId);

            if (appointment == null)
            {
                return HttpNotFound();
            }

            var visit = new Visit
            {
                AppointmentId = appointmentId,
                DoctorId = appointment.DoctorId,
                PatientId = appointment.PatientId,
                CreatedAt = DateTime.Now
            };

            return View(visit);
        }

        // POST: Visit/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "VisitId,AppointmentId,DoctorId,PatientId,Notes,Diagnosis,CreatedAt")] Visit visit)
        {
            if (ModelState.IsValid)
            {
                db.Visits.Add(visit);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(visit);
        }

        // GET: Visit/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Visit visit = db.Visits.Find(id);
            if (visit == null)
            {
                return HttpNotFound();
            }
            return View(visit);
        }

        // POST: Visit/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "VisitId,AppointmentId,DoctorId,PatientId,Notes,Diagnosis,CreatedAt")] Visit visit)
        {
            if (ModelState.IsValid)
            {
                db.Entry(visit).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(visit);
        }

        // GET: Visit/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Visit visit = db.Visits.Find(id);
            if (visit == null)
            {
                return HttpNotFound();
            }
            return View(visit);
        }

        // POST: Visit/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Visit visit = db.Visits.Find(id);
            db.Visits.Remove(visit);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: Visit/Prescriptions/5
        public ActionResult Prescriptions(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var prescriptions = db.Prescriptions
                .Where(p => p.VisitId == id)
                .Include(p => p.Medicine)
                .ToList();

            ViewBag.VisitId = id;
            return View(prescriptions);
        }

        // GET: Visit/AddPrescription/5
        public ActionResult AddPrescription(int visitId)
        {
            var visit = db.Visits.Find(visitId);
            if (visit == null)
            {
                return HttpNotFound();
            }

            ViewBag.VisitId = visitId;
            ViewBag.MedicineId = new SelectList(db.Medicines, "MedicineId", "Name");
            return View();
        }

        // POST: Visit/AddPrescription/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddPrescription([Bind(Include = "PrescriptionId,VisitId,MedicineId,Dosage,Frequency,Duration")] Prescription prescription)
        {
            if (ModelState.IsValid)
            {
                db.Prescriptions.Add(prescription);
                db.SaveChanges();
                return RedirectToAction("Prescriptions", new { id = prescription.VisitId });
            }

            ViewBag.VisitId = prescription.VisitId;
            ViewBag.MedicineId = new SelectList(db.Medicines, "MedicineId", "Name", prescription.MedicineId);
            return View(prescription);
        }

        // GET: Visit/EditPrescription/5
        public ActionResult EditPrescription(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Prescription prescription = db.Prescriptions.Find(id);
            if (prescription == null)
            {
                return HttpNotFound();
            }
            ViewBag.MedicineId = new SelectList(db.Medicines, "MedicineId", "Name", prescription.MedicineId);
            return View(prescription);
        }

        // POST: Visit/EditPrescription/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPrescription([Bind(Include = "PrescriptionId,VisitId,MedicineId,Dosage,Frequency,Duration")] Prescription prescription)
        {
            if (ModelState.IsValid)
            {
                db.Entry(prescription).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Prescriptions", new { id = prescription.VisitId });
            }
            ViewBag.MedicineId = new SelectList(db.Medicines, "MedicineId", "Name", prescription.MedicineId);
            return View(prescription);
        }

        // GET: Visit/DeletePrescription/5
        public ActionResult DeletePrescription(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Prescription prescription = db.Prescriptions.Find(id);
            if (prescription == null)
            {
                return HttpNotFound();
            }
            return View(prescription);
        }

        // POST: Visit/DeletePrescription/5
        [HttpPost, ActionName("DeletePrescription")]
        [ValidateAntiForgeryToken]
        public ActionResult DeletePrescriptionConfirmed(int id)
        {
            Prescription prescription = db.Prescriptions.Find(id);
            var visitId = prescription.VisitId;
            db.Prescriptions.Remove(prescription);
            db.SaveChanges();
            return RedirectToAction("Prescriptions", new { id = visitId });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
