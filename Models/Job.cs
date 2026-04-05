using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Net.Mime.MediaTypeNames;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace ElevateWorkForcePortal.Models
{
    public class Job
    {
        [Key]
        public int JobId { get; set; }

        [Required]
        [Display(Name = "Job Title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Display(Name = "Salary Range")]
        public string? SalaryRange { get; set; }

        [Display(Name = "Job Type")]
        public string? JobType { get; set; }

        public string? Requirements { get; set; }

        [Display(Name = "Required Skills")]
        public string? RequiredSkills { get; set; }

        [Display(Name = "Experience Required")]
        public string? ExperienceRequired { get; set; }

        public string? Benefits { get; set; }

        [Display(Name = "Application Deadline")]
        [DataType(DataType.Date)]
        public DateTime? Deadline { get; set; }

        [Display(Name = "Posted Date")]
        public DateTime PostedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public int ViewsCount { get; set; } = 0;

        // Foreign Keys
        public string? CompanyId { get; set; }

        // Navigation Properties
        [ForeignKey("CompanyId")]
        public virtual Company? Company { get; set; }

        public virtual ICollection<Application>? Applications { get; set; }
    }
}