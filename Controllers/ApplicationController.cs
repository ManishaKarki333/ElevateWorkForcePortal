using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ElevateWorkForcePortal.Data;
using ElevateWorkForcePortal.Models;

namespace ElevateWorkForcePortal.Controllers
{
    [Authorize]
    public class ApplicationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplicationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Apply for a job - GET
        [Authorize(Roles = "JobSeeker")]
        public async Task<IActionResult> Apply(int jobId)
        {
            var job = await _context.Jobs
                .Include(j => j.Company)
                .FirstOrDefaultAsync(j => j.JobId == jobId);

            if (job == null)
            {
                return NotFound();
            }

            // Check if already applied
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);
            var existingApplication = await _context.Applications
                .FirstOrDefaultAsync(a => a.JobId == jobId && a.UserId == user.Id);

            if (existingApplication != null)
            {
                TempData["Error"] = "You have already applied for this job!";
                return RedirectToAction("Details", "Job", new { id = jobId });
            }

            ViewBag.Job = job;
            return View();
        }

        // Apply for a job - POST
        [Authorize(Roles = "JobSeeker")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int jobId, string coverLetter)
        {
            var job = await _context.Jobs.FindAsync(jobId);
            if (job == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);

            // Check if already applied
            var existingApplication = await _context.Applications
                .FirstOrDefaultAsync(a => a.JobId == jobId && a.UserId == user.Id);

            if (existingApplication != null)
            {
                TempData["Error"] = "You have already applied for this job!";
                return RedirectToAction("Details", "Job", new { id = jobId });
            }

            // Get or create JobSeeker profile
            var jobSeeker = await _context.JobSeekers.FirstOrDefaultAsync(js => js.UserId == user.Id);
            if (jobSeeker == null)
            {
                jobSeeker = new JobSeeker
                {
                    JobSeekerId = Guid.NewGuid().ToString(),
                    UserId = user.Id
                };
                _context.JobSeekers.Add(jobSeeker);
                await _context.SaveChangesAsync();
            }

            var application = new ElevateWorkForcePortal.Models.Application
            {
                JobId = jobId,
                UserId = user.Id,
                JobSeekerId = jobSeeker.JobSeekerId,
                CoverLetter = coverLetter,
                Status = "Pending",
                AppliedDate = DateTime.Now
            };

            _context.Applications.Add(application);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Application submitted successfully!";
            return RedirectToAction("MyApplications");
        }

        // My Applications
        [Authorize(Roles = "JobSeeker")]
        public async Task<IActionResult> MyApplications()
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);
            var applications = await _context.Applications
                .Include(a => a.Job)
                .ThenInclude(j => j.Company)
                .Where(a => a.UserId == user.Id)
                .OrderByDescending(a => a.AppliedDate)
                .ToListAsync();

            return View(applications);
        }
    }
}