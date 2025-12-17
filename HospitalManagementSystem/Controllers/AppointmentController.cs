using HospitalManagementSystem.Models;
using Microsoft.AspNet.Identity;
using System.Data.Entity;
using System.Web.Mvc;

namespace HospitalManagementSystem.Controllers
{
    [Authorize]
    public class AppointmentController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Appointment
        public ActionResult Index()
        {
            var userId = User.Identity.GetUserId();
            var user = db.Users.Find(userId);
            var appointments = new List<Appointment>();

            if (User.IsInRole("Patient"))
            {
                var patient = db.Patients.FirstOrDefault(p => p.UserId == userId);
                if (patient != null)
                {
                    appointments = db.Appointments
                        .Where(a => a.PatientId == patient.PatientId)
                        .Include(a => a.Doctor)
                        .Include(a => a.Patient)
                        .OrderBy(a => a.SlotDateTime)
                        .ToList();
                }
            }
            else if (User.IsInRole("Doctor"))
            {
                var doctor = db.Doctors.FirstOrDefault(d => d.UserId == userId);
                if (doctor != null)
                {
                    appointments = db.Appointments
                        .Where(a => a.DoctorId == doctor.DoctorId)
                        .Include(a => a.Doctor)
                        .Include(a => a.Patient)
                        .OrderBy(a => a.SlotDateTime)
                        .ToList();
                }
            }
            else if (User.IsInRole("Admin"))
            {
                appointments = db.Appointments
                    .Include(a => a.Doctor)
                    .Include(a => a.Patient)
                    .OrderBy(a => a.SlotDateTime)
                    .ToList();
            }

            return View(appointments);
        }

        // GET: Appointment/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Appointment appointment = db.Appointments.Find(id);
            if (appointment == null)
            {
                return HttpNotFound();
            }
            return View(appointment);
        }

        // GET: Appointment/Create
        public ActionResult Create()
        {
            var userId = User.Identity.GetUserId();
            var patient = db.Patients.FirstOrDefault(p => p.UserId == userId);
            if (patient == null)
            {
                TempData["Error"] = "You must complete your patient profile before booking an appointment.";
                return RedirectToAction("Create", "Patient");
            }

            ViewBag.DoctorId = new SelectList(db.Doctors.Include(d => d.User), "DoctorId", "User.Name");
            ViewBag.PatientId = new SelectList(new[] { patient }, "PatientId", "User.Name");
            return View();
        }

        // POST: Appointment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "AppointmentId,PatientId,DoctorId,SlotDateTime,Status")] Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                appointment.CreatedAt = DateTime.Now;
                appointment.UpdatedAt = DateTime.Now;
                appointment.Status = "Scheduled";
                db.Appointments.Add(appointment);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            var userId = User.Identity.GetUserId();
            var patient = db.Patients.FirstOrDefault(p => p.UserId == userId);
            ViewBag.DoctorId = new SelectList(db.Doctors.Include(d => d.User), "DoctorId", "User.Name", appointment.DoctorId);
            ViewBag.PatientId = new SelectList(new[] { patient }, "PatientId", "User.Name", appointment.PatientId);
            return View(appointment);
        }

        // GET: Appointment/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Appointment appointment = db.Appointments.Find(id);
            if (appointment == null)
            {
                return HttpNotFound();
            }

            var userId = User.Identity.GetUserId();
            var patient = db.Patients.FirstOrDefault(p => p.UserId == userId);
            ViewBag.DoctorId = new SelectList(db.Doctors.Include(d => d.User), "DoctorId", "User.Name", appointment.DoctorId);
            ViewBag.PatientId = new SelectList(new[] { patient }, "PatientId", "User.Name", appointment.PatientId);
            return View(appointment);
        }

        // POST: Appointment/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "AppointmentId,PatientId,DoctorId,SlotDateTime,Status,CreatedAt,UpdatedAt")] Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                appointment.UpdatedAt = DateTime.Now;
                db.Entry(appointment).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            var userId = User.Identity.GetUserId();
            var patient = db.Patients.FirstOrDefault(p => p.UserId == userId);
            ViewBag.DoctorId = new SelectList(db.Doctors.Include(d => d.User), "DoctorId", "User.Name", appointment.DoctorId);
            ViewBag.PatientId = new SelectList(new[] { patient }, "PatientId", "User.Name", appointment.PatientId);
            return View(appointment);
        }

        // GET: Appointment/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Appointment appointment = db.Appointments.Find(id);
            if (appointment == null)
            {
                return HttpNotFound();
            }
            return View(appointment);
        }

        // POST: Appointment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Appointment appointment = db.Appointments.Find(id);
            db.Appointments.Remove(appointment);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: Appointment/Book
        public ActionResult Book()
        {
            var userId = User.Identity.GetUserId();
            var patient = db.Patients.FirstOrDefault(p => p.UserId == userId);
            if (patient == null)
            {
                TempData["Error"] = "You must complete your patient profile before booking an appointment.";
                return RedirectToAction("Create", "Patient");
            }

            ViewBag.DoctorId = new SelectList(db.Doctors.Include(d => d.User), "DoctorId", "User.Name");
            ViewBag.PatientId = patient.PatientId;
            return View();
        }

        // POST: Appointment/Book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Book([Bind(Include = "DoctorId,SlotDateTime")] Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                var userId = User.Identity.GetUserId();
                var patient = db.Patients.FirstOrDefault(p => p.UserId == userId);
                if (patient == null)
                {
                    TempData["Error"] = "You must complete your patient profile before booking an appointment.";
                    return RedirectToAction("Create", "Patient");
                }

                appointment.PatientId = patient.PatientId;
                appointment.CreatedAt = DateTime.Now;
                appointment.UpdatedAt = DateTime.Now;
                appointment.Status = "Scheduled";

                db.Appointments.Add(appointment);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.DoctorId = new SelectList(db.Doctors.Include(d => d.User), "DoctorId", "User.Name", appointment.DoctorId);
            return View(appointment);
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
