using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ElevateWorkForcePortal.Data;
using ElevateWorkForcePortal.Models;

namespace ElevateWorkForcePortal.Controllers
{
    [Authorize(Roles = "Company")]
    public class CompanyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CompanyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Create Company Profile - GET
        [HttpGet]
        public async Task<IActionResult> CreateProfile()
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Check if company already exists
            var existingCompany = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user.Id);
            if (existingCompany != null)
            {
                TempData["Info"] = "You already have a company profile!";
                return RedirectToAction("Company", "Dashboard");
            }

            return View();
        }

        // Create Company Profile - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProfile(Company company)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);

                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                company.CompanyId = Guid.NewGuid().ToString();
                company.UserId = user.Id;
                company.CreatedAt = DateTime.Now;

                _context.Companies.Add(company);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Company profile created successfully!";
                return RedirectToAction("Company", "Dashboard");
            }

            return View(company);
        }
    }
}