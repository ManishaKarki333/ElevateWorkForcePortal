using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ElevateWorkForcePortal.Data;
using ElevateWorkForcePortal.Models;

namespace ElevateWorkForcePortal.Controllers
{
    public class JobController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all jobs with search and filters
        public async Task<IActionResult> Index(string searchTerm, string jobType, string location, string salaryRange)
        {
            var jobs = await _context.Jobs
                .Include(j => j.Company)
                .Where(j => j.IsActive)
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();

            // Apply filters in memory
            if (!string.IsNullOrEmpty(searchTerm))
            {
                jobs = jobs.Where(j => (j.Title != null && j.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                                       (j.Company != null && j.Company.CompanyName != null && j.Company.CompanyName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
                           .ToList();
            }

            if (!string.IsNullOrEmpty(jobType) && jobType != "All")
            {
                jobs = jobs.Where(j => j.JobType == jobType).ToList();
            }

            if (!string.IsNullOrEmpty(location) && location != "All")
            {
                jobs = jobs.Where(j => j.Location != null && j.Location.Contains(location, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedJobType = jobType;
            ViewBag.SelectedLocation = location;
            ViewBag.SelectedSalary = salaryRange;

            return View(jobs);
        }

        // Rest of your methods (Details, Create, SaveJob, SavedJobs, etc.)
    }
}