using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElevateWorkForcePortal.Models
{
    public class JobSeeker
    {
        [Key]
        public string JobSeekerId { get; set; } = string.Empty;

        public string? Skills { get; set; }

        public string? Experience { get; set; }

        public string? Education { get; set; }

        public string? ResumePath { get; set; }

        // Foreign Key to User
        public string? UserId { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public virtual ICollection<Application>? Applications { get; set; }
        public virtual ICollection<SavedJob>? SavedJobs { get; set; }
    }
}