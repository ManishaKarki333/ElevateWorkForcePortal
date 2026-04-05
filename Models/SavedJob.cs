using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElevateWorkForcePortal.Models
{
    public class SavedJob
    {
        [Key]
        public int SavedJobId { get; set; }

        public int JobId { get; set; }
        public string? JobSeekerId { get; set; }
        public DateTime SavedDate { get; set; } = DateTime.Now;

        [ForeignKey("JobId")]
        public virtual Job? Job { get; set; }

        [ForeignKey("JobSeekerId")]
        public virtual JobSeeker? JobSeeker { get; set; }
    }
}