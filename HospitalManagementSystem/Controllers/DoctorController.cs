using HospitalManagementSystem.Models;
using Microsoft.AspNet.Identity;
using System.Data.Entity;
using System.Web.Mvc;

namespace HospitalManagementSystem.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class DoctorController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Doctor
        public ActionResult Index()
        {
            var userId = User.Identity.GetUserId();
            var doctor = db.Doctors
                .Include(d => d.Specialty)
                .FirstOrDefault(d => d.UserId == userId);

            if (doctor == null)
            {
                return RedirectToAction("Create");
            }

            return View(doctor);
        }

        // GET: Doctor/Create
        public ActionResult Create()
        {
            ViewBag.SpecialtyId = new SelectList(db.Specialties, "SpecialtyId", "Name");
            return View();
        }

        // POST: Doctor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "DoctorId,SpecialtyId,Qualifications,ConsultationFee,ExperienceYears,Bio,Availability")] Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                doctor.UserId = User.Identity.GetUserId();
                db.Doctors.Add(doctor);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.SpecialtyId = new SelectList(db.Specialties, "SpecialtyId", "Name", doctor.SpecialtyId);
            return View(doctor);
        }

        // GET: Doctor/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var userId = User.Identity.GetUserId();
            var doctor = db.Doctors
                .Include(d => d.Specialty)
                .FirstOrDefault(d => d.DoctorId == id && d.UserId == userId);

            if (doctor == null)
            {
                return HttpNotFound();
            }

            ViewBag.SpecialtyId = new SelectList(db.Specialties, "SpecialtyId", "Name", doctor.SpecialtyId);
            return View(doctor);
        }

        // POST: Doctor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "DoctorId,SpecialtyId,Qualifications,ConsultationFee,ExperienceYears,Bio,Availability")] Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                db.Entry(doctor).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.SpecialtyId = new SelectList(db.Specialties, "SpecialtyId", "Name", doctor.SpecialtyId);
            return View(doctor);
        }

        // GET: Doctor/Appointments
        public ActionResult Appointments()
        {
            var userId = User.Identity.GetUserId();
            var doctor = db.Doctors.FirstOrDefault(d => d.UserId == userId);

            if (doctor == null)
            {
                return RedirectToAction("Create");
            }

            var appointments = db.Appointments
                .Where(a => a.DoctorId == doctor.DoctorId)
                .Include(a => a.Patient)
                .OrderBy(a => a.SlotDateTime)
                .ToList();

            return View(appointments);
        }

        // GET: Doctor/Schedule
        public ActionResult Schedule()
        {
            var userId = User.Identity.GetUserId();
            var doctor = db.Doctors.FirstOrDefault(d => d.UserId == userId);

            if (doctor == null)
            {
                return RedirectToAction("Create");
            }

            var schedule = db.Schedules
                .Where(s => s.DoctorId == doctor.DoctorId)
                .OrderBy(s => s.DayOfWeek)
                .ThenBy(s => s.StartTime)
                .ToList();

            return View(schedule);
        }

        // GET: Doctor/Schedule/Create
        public ActionResult CreateSchedule()
        {
            var userId = User.Identity.GetUserId();
            var doctor = db.Doctors.FirstOrDefault(d => d.UserId == userId);

            if (doctor == null)
            {
                return RedirectToAction("Create");
            }

            ViewBag.DoctorId = doctor.DoctorId;
            return View();
        }

        // POST: Doctor/Schedule/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateSchedule([Bind(Include = "ScheduleId,DoctorId,DayOfWeek,StartTime,EndTime")] Schedule schedule)
        {
            if (ModelState.IsValid)
            {
                db.Schedules.Add(schedule);
                db.SaveChanges();
                return RedirectToAction("Schedule");
            }

            return View(schedule);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        // GET: Doctor/Schedule/Edit/5
        public ActionResult EditSchedule(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var userId = User.Identity.GetUserId();
            var doctor = db.Doctors.FirstOrDefault(d => d.UserId == userId);

            if (doctor == null)
            {
                return RedirectToAction("Create");
            }

            var schedule = db.Schedules.FirstOrDefault(s => s.ScheduleId == id && s.DoctorId == doctor.DoctorId);

            if (schedule == null)
            {
                return HttpNotFound();
            }

            return View(schedule);
        }

        // POST: Doctor/Schedule/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditSchedule([Bind(Include = "ScheduleId,DoctorId,DayOfWeek,StartTime,EndTime")] Schedule schedule)
        {
            if (ModelState.IsValid)
            {
                db.Entry(schedule).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Schedule");
            }

            return View(schedule);
        }

        // GET: Doctor/Schedule/Delete/5
        public ActionResult DeleteSchedule(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var userId = User.Identity.GetUserId();
            var doctor = db.Doctors.FirstOrDefault(d => d.UserId == userId);

            if (doctor == null)
            {
                return RedirectToAction("Create");
            }

            var schedule = db.Schedules.FirstOrDefault(s => s.ScheduleId == id && s.DoctorId == doctor.DoctorId);

            if (schedule == null)
            {
                return HttpNotFound();
            }

            return View(schedule);
        }

        // POST: Doctor/Schedule/Delete/5
        [HttpPost, ActionName("DeleteSchedule")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteScheduleConfirmed(int id)
        {
            var userId = User.Identity.GetUserId();
            var doctor = db.Doctors.FirstOrDefault(d => d.UserId == userId);

            if (doctor == null)
            {
                return RedirectToAction("Create");
            }

            var schedule = db.Schedules.FirstOrDefault(s => s.ScheduleId == id && s.DoctorId == doctor.DoctorId);

            if (schedule != null)
            {
                db.Schedules.Remove(schedule);
                db.SaveChanges();
            }

            return RedirectToAction("Schedule");
        }

    }
}
