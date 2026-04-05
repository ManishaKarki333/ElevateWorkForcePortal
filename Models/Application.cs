using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElevateWorkForcePortal.Models
{
    public class Application
    {
        [Key]
        public int ApplicationId { get; set; }

        public string? CoverLetter { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime AppliedDate { get; set; } = DateTime.Now;

        // Foreign Keys
        public int JobId { get; set; }
        public string? UserId { get; set; }
        public string? JobSeekerId { get; set; }

        // Navigation Properties
        [ForeignKey("JobId")]
        public virtual Job? Job { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("JobSeekerId")]
        public virtual JobSeeker? JobSeeker { get; set; }
    }
}