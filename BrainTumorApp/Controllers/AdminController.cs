using BrainTumorApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BrainTumorApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Check if admin is logged in
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserRole") == "Admin";
        }

        // GET: Admin Dashboard
        public IActionResult Dashboard()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            ViewBag.TotalScans = _db.ScanResults.Count();
            ViewBag.TumorCount = _db.ScanResults.Count(s => s.Prediction == "Tumor Detected");
            ViewBag.NoTumorCount = _db.ScanResults.Count(s => s.Prediction == "No Tumor");
            ViewBag.TotalUsers = _db.Users.Count();
            ViewBag.TotalDoctors = _db.Users.Count(u => u.Role == "Doctor");
            ViewBag.TotalPatients = _db.Users.Count(u => u.Role == "Patient");

            ViewBag.RecentScans = _db.ScanResults
                .OrderByDescending(s => s.UploadDate)
                .Take(5)
                .ToList();

            ViewBag.AllUsers = _db.Users.ToList();

            return View();
        }

        // POST: Delete a user
        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var user = _db.Users.Find(id);
            if (user != null)
            {
                // Delete their scans first
                var scans = _db.ScanResults.Where(s => s.UserId == id).ToList();
                _db.ScanResults.RemoveRange(scans);
                _db.Users.Remove(user);
                _db.SaveChanges();
            }

            return RedirectToAction("Dashboard");
        }

        // POST: Delete a scan
        [HttpPost]
        public IActionResult DeleteScan(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var scan = _db.ScanResults.Find(id);
            if (scan != null)
            {
                _db.ScanResults.Remove(scan);
                _db.SaveChanges();
            }

            return RedirectToAction("Dashboard");
        }
    }
}