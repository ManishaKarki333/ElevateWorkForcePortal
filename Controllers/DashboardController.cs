using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ElevateWorkForcePortal.Data;
using ElevateWorkForcePortal.Models;

namespace ElevateWorkForcePortal.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Company Dashboard
        [Authorize(Roles = "Company")]
        public async Task<IActionResult> Company()
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (company == null)
            {
                TempData["Info"] = "Please complete your company profile first.";
                return RedirectToAction("CreateProfile", "Company");
            }

            var jobs = await _context.Jobs
                .Where(j => j.CompanyId == company.CompanyId)
                .Include(j => j.Applications)
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();

            ViewBag.Company = company;
            ViewBag.TotalJobs = jobs.Count;
            ViewBag.ActiveJobs = jobs.Count(j => j.IsActive);
            ViewBag.TotalApplications = jobs.Sum(j => j.Applications?.Count ?? 0);
            ViewBag.TotalViews = jobs.Sum(j => j.ViewsCount);

            return View(jobs);
        }

        // Admin Dashboard
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Admin()
        {
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalCompanies = await _context.Companies.CountAsync();
            ViewBag.TotalJobSeekers = await _context.JobSeekers.CountAsync();
            ViewBag.TotalJobs = await _context.Jobs.CountAsync();
            ViewBag.TotalApplications = await _context.Applications.CountAsync();
            ViewBag.ActiveJobs = await _context.Jobs.CountAsync(j => j.IsActive);
            ViewBag.PendingApplications = await _context.Applications.CountAsync(a => a.Status == "Pending");

            return View();
        }
    }
}