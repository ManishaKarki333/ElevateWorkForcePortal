using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElevateWorkForcePortal.Models
{
    public class Company
    {
        [Key]
        public string CompanyId { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? Website { get; set; }

        public string? Industry { get; set; }

        [Display(Name = "Company Size")]
        public string? CompanySize { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Foreign Key to User
        public string? UserId { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public virtual ICollection<Job>? Jobs { get; set; }
    }
}