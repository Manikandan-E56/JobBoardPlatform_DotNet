using JobBoardPlatform.Data;
using JobBoardPlatform.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobBoardPlatform.Controllers
{
    public class JobApplicationsController : Controller
    {
        private readonly DataDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public JobApplicationsController(DataDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize(Roles = "JobSeeker")]
        [HttpGet]
        public IActionResult Apply(int jobPostId)
        {
            var model = new JobApplication { JobPostId = jobPostId };
            return View(model);
        }

        [Authorize(Roles = "JobSeeker")]
        [HttpPost]
        public async Task<IActionResult> Apply(JobApplication application)
        {
            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);
                application.JobSeekerId = userId;
                application.AppliedOn = DateTime.Now;

                _context.JobApplications.Add(application);
                await _context.SaveChangesAsync();
                return RedirectToAction("PublicList", "JobPosts");
            }

            return View(application);
        }
        [Authorize(Roles = "JobSeeker")]
        public async Task<IActionResult> MyApplications()
        {
            var user = await _userManager.GetUserAsync(User);
            var applications = await _context.JobApplications
                .Where(a => a.JobSeekerId == user.Id)
                .Include(a => a.JobPost)
                .ToListAsync();

            return View(applications);
        }
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> ReceivedApplications()
        {
            var userId = _userManager.GetUserId(User);
            var applications = await _context.JobApplications
                .Include(a => a.JobPost)
                .Include(a => a.JobSeeker)
                .Where(a => a.JobPost.EmployerId == userId)
                .ToListAsync();

            return View(applications);
        }
    }
}
