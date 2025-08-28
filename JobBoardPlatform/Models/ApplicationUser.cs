using Microsoft.AspNetCore.Identity;

namespace JobBoardPlatform
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? ResumeUrl { get; set; }
    }
}
