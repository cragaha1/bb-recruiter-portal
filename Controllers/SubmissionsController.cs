using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruiterPortal.Data;
using RecruiterPortal.Models;

namespace RecruiterPortal.Controllers
{
    public class SubmissionsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public SubmissionsController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CandidateSubmissionViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CandidateSubmissionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string normalizedCandidateName = model.CandidateName.Trim();
            string normalizedPhone = model.Phone.Trim();
            string normalizedRole = string.IsNullOrWhiteSpace(model.Role) ? string.Empty : model.Role.Trim();
            string normalizedEmployerName = string.IsNullOrWhiteSpace(model.EmployerName) ? string.Empty : model.EmployerName.Trim();
            string normalizedEmail = string.IsNullOrWhiteSpace(model.Email) ? string.Empty : model.Email.Trim();

            bool exists = await _context.CandidateSubmissions.AnyAsync(x =>
                x.CandidateName == normalizedCandidateName &&
                x.Phone == normalizedPhone &&
                (x.EmployerName ?? string.Empty) == normalizedEmployerName &&
                (x.Email ?? string.Empty) == normalizedEmail
            );

            if (exists)
            {
                ModelState.AddModelError(string.Empty, "A record with the same Candidate Name, Phone, Employer Name, and Email already exists.");
                return View(model);
            }

            var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
            var extension = Path.GetExtension(model.ResumeFile!.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("ResumeFile", "Only PDF, DOC, and DOCX files are allowed.");
                return View(model);
            }

            if (model.ResumeFile.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("ResumeFile", "File size cannot exceed 5 MB.");
                return View(model);
            }

            string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            string originalFileName = Path.GetFileName(model.ResumeFile.FileName);
            string storedFileName = $"{Guid.NewGuid()}_{originalFileName}";
            string fullFilePath = Path.Combine(uploadsFolder, storedFileName);

            using (var stream = new FileStream(fullFilePath, FileMode.Create))
            {
                await model.ResumeFile.CopyToAsync(stream);
            }

            var entity = new CandidateSubmission
            {
                CandidateName = normalizedCandidateName,
                Phone = normalizedPhone,
                Role = string.IsNullOrWhiteSpace(model.Role) ? null : normalizedRole,
                EmployerName = string.IsNullOrWhiteSpace(model.EmployerName) ? null : normalizedEmployerName,
                Email = string.IsNullOrWhiteSpace(model.Email) ? null : normalizedEmail,
                ResumeFileName = originalFileName,
                StoredFileName = storedFileName,
                ResumeFilePath = $"/uploads/{storedFileName}",
                CreatedAt = DateTime.UtcNow
            };

            _context.CandidateSubmissions.Add(entity);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Saved successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var submission = await _context.CandidateSubmissions.FindAsync(id);

            if (submission == null)
            {
                TempData["ErrorMessage"] = "Record not found.";
                return RedirectToAction(nameof(Index));
            }

            if (!string.IsNullOrWhiteSpace(submission.StoredFileName))
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                string fullFilePath = Path.Combine(uploadsFolder, submission.StoredFileName);

                if (System.IO.File.Exists(fullFilePath))
                {
                    System.IO.File.Delete(fullFilePath);
                }
            }

            _context.CandidateSubmissions.Remove(submission);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Record deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        // [HttpGet]
        // public async Task<IActionResult> Index()
        // {
        //     var submissions = await _context.CandidateSubmissions
        //         .OrderByDescending(x => x.CreatedAt)
        //         .ToListAsync();

        //     return View(submissions);
        // }
        [HttpGet]
        public async Task<IActionResult> Index(string searchTerm)
        {
            IQueryable<CandidateSubmission> query = _context.CandidateSubmissions;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.Trim();

                query = query.Where(x =>
                    x.CandidateName.Contains(term) ||
                    x.Phone.Contains(term) ||
                    (x.Role != null && x.Role.Contains(term)) ||
                    (x.EmployerName != null && x.EmployerName.Contains(term)) ||
                    (x.Email != null && x.Email.Contains(term))
                );
            }

            var submissions = await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            ViewBag.SearchTerm = searchTerm;

            return View(submissions);
        }

        [HttpGet]
        public async Task<IActionResult> Download(int id)
        {
            var submission = await _context.CandidateSubmissions.FindAsync(id);

            if (submission == null || string.IsNullOrWhiteSpace(submission.StoredFileName))
            {
                return NotFound();
            }

            string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            string fullFilePath = Path.Combine(uploadsFolder, submission.StoredFileName);

            if (!System.IO.File.Exists(fullFilePath))
            {
                return NotFound();
            }

            var memory = new MemoryStream();
            using (var stream = new FileStream(fullFilePath, FileMode.Open, FileAccess.Read))
            {
                await stream.CopyToAsync(memory);
            }

            memory.Position = 0;

            string contentType = "application/octet-stream";
            var extension = Path.GetExtension(submission.ResumeFileName ?? string.Empty).ToLowerInvariant();

            if (extension == ".pdf")
                contentType = "application/pdf";
            else if (extension == ".doc")
                contentType = "application/msword";
            else if (extension == ".docx")
                contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

            return File(memory, contentType, submission.ResumeFileName ?? "resume");
        }
    }
}