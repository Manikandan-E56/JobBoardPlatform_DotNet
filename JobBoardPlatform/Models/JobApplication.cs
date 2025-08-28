using System.ComponentModel.DataAnnotations;

namespace JobBoardPlatform.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        public int JobPostId { get; set; }
        public JobPost? JobPost { get; set; }

        public string? JobSeekerId { get; set; }
        public ApplicationUser? JobSeeker { get; set; }

        [Required]
        public string? Message { get; set; }

        [Required]
        public string? ResumeUrl { get; set; }

        public string Status { get; set; } = "Applied";
        public DateTime AppliedOn { get; set; } = DateTime.Now;
    }
}
