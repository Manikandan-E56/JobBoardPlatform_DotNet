using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobBoardPlatform.Models
{
    public class JobPost
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Job title is required.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Job description is required.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location is required.")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Salary range is required.")]
        public string SalaryRange { get; set; } = string.Empty;

        [Required(ErrorMessage = "Job type is required.")]
        public string JobType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Company name is required.")]
        public string CompanyName { get; set; } = string.Empty;  // ✅ Made Required

        public DateTime ExpirationDate { get; set; }

        public string? EmployerId { get; set; }

        [ForeignKey("EmployerId")]
        public ApplicationUser? Employer { get; set; }
    }
}
