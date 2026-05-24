using BrainTumorApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BrainTumorApp.Controllers
{
    public class ScanController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ScanController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // GET: Upload page
        public IActionResult Upload()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var role = HttpContext.Session.GetString("UserRole");
            if (role == "Patient")
                return RedirectToAction("MyScans");

            return View();
        }

        // POST: Handle uploaded MRI image
        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile imageFile)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            if (imageFile == null || imageFile.Length == 0)
            {
                ViewBag.Error = "Please select an image file.";
                return View();
            }

            var allowedTypes = new[] { "image/jpeg", "image/png", "image/jpg" };
            if (!allowedTypes.Contains(imageFile.ContentType.ToLower()))
            {
                ViewBag.Error = "Only JPG and PNG files are allowed.";
                return View();
            }

            // Save image to wwwroot/uploads/
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var uploadPath = Path.Combine(_env.WebRootPath, "uploads", fileName);

            using (var stream = new FileStream(uploadPath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            // Dummy AI Prediction
            var random = new Random();
            string prediction;
            double confidence;

            if (random.Next(0, 2) == 1)
            {
                prediction = "Tumor Detected";
                confidence = Math.Round(random.NextDouble() * 20 + 75, 1);
            }
            else
            {
                prediction = "No Tumor";
                confidence = Math.Round(random.NextDouble() * 15 + 82, 1);
            }

            // Save result to database
            var userId = HttpContext.Session.GetInt32("UserId").Value;
            var scan = new ScanResult
            {
                UserId = userId,
                ImagePath = fileName,
                Prediction = prediction,
                Confidence = confidence,
                UploadDate = DateTime.Now
            };

            _db.ScanResults.Add(scan);
            await _db.SaveChangesAsync();

            TempData["Prediction"] = prediction;
            TempData["Confidence"] = confidence.ToString();
            TempData["ImagePath"] = fileName;
            TempData["UploadDate"] = DateTime.Now.ToString("dd MMM yyyy, hh:mm tt");

            return RedirectToAction("Result");
        }

        // GET: Result page
        public IActionResult Result()
        {
            if (TempData["Prediction"] == null)
                return RedirectToAction("Upload");

            ViewBag.Prediction = TempData["Prediction"];
            ViewBag.Confidence = TempData["Confidence"];
            ViewBag.ImagePath = TempData["ImagePath"];
            ViewBag.UploadDate = TempData["UploadDate"];
            ViewBag.UserName = HttpContext.Session.GetString("UserName");

            return View();
        }

        // GET: History page (Doctor sees own, Admin sees all)
        public IActionResult History()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetInt32("UserId").Value;
            var role = HttpContext.Session.GetString("UserRole");

            List<ScanResult> scans;

            if (role == "Admin")
                scans = _db.ScanResults
                           .OrderByDescending(s => s.UploadDate)
                           .ToList();
            else
                scans = _db.ScanResults
                           .Where(s => s.UserId == userId)
                           .OrderByDescending(s => s.UploadDate)
                           .ToList();

            return View(scans);
        }

        // GET: Patient only - view own scans
        public IActionResult MyScans()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var role = HttpContext.Session.GetString("UserRole");
            if (role == "Admin" || role == "Doctor")
                return RedirectToAction("Upload");

            var userId = HttpContext.Session.GetInt32("UserId").Value;
            var scans = _db.ScanResults
                           .Where(s => s.UserId == userId)
                           .OrderByDescending(s => s.UploadDate)
                           .ToList();

            return View(scans);
        }

        // GET: Doctor Dashboard
        public IActionResult DoctorDashboard()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Doctor")
                return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetInt32("UserId").Value;

            ViewBag.TotalScans = _db.ScanResults
                .Count(s => s.UserId == userId);

            ViewBag.TumorCount = _db.ScanResults
                .Count(s => s.UserId == userId && s.Prediction == "Tumor Detected");

            ViewBag.NoTumorCount = _db.ScanResults
                .Count(s => s.UserId == userId && s.Prediction == "No Tumor");

            ViewBag.RecentScans = _db.ScanResults
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.UploadDate)
                .Take(5)
                .ToList();

            ViewBag.DoctorName = HttpContext.Session.GetString("UserName");

            return View();
        }
    }
}