using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JobBoardPlatform.Data;
using JobBoardPlatform.Models;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;

namespace JobBoardPlatform.Controllers
{
    [Authorize(Roles = "Employer,Admin")] // Allow authenticated users by default
    public class JobPostsController : Controller
    {
        private readonly DataDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public JobPostsController(DataDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize(Roles = "Employer,Admin")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var jobs = await _context.JobPosts
                .Where(j => j.EmployerId == userId)
                .ToListAsync();
            return View(jobs);
        }

        // ✅ Employer: Create Job
        [Authorize(Roles = "Employer")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(JobPost jobPost)
        {
            if (ModelState.IsValid)
            {
                // Get the current logged-in employer
                var user = await _userManager.GetUserAsync(User);
                jobPost.EmployerId = user.Id;

                // CompanyName will be automatically set from the form submission
                _context.Add(jobPost);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(MyJobs)); // Redirect to Employer's job list
            }

            // If validation fails, redisplay form with errors
            return View(jobPost);
        }


        // GET: JobPosts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var jobPost = await _context.JobPosts.FindAsync(id);
           
            var isAdmin = User.IsInRole("Admin");

            if (jobPost == null || jobPost.EmployerId != _userManager.GetUserId(User) && !isAdmin)
                return Unauthorized();

            return View(jobPost);
        }

        // POST: JobPosts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Employer,Admin")]
        public async Task<IActionResult> Edit(int id, JobPost updatedJobPost)
        {
            if (!ModelState.IsValid)
                return View(updatedJobPost);

            var existingJobPost = await _context.JobPosts.FindAsync(id);
            if (existingJobPost == null)
                return NotFound();
            var isAdmin = User.IsInRole("Admin");

            if (existingJobPost.EmployerId != _userManager.GetUserId(User)&& !isAdmin)
                return Unauthorized();

            // Preserve uneditable fields
            updatedJobPost.CompanyName = existingJobPost.CompanyName;
            updatedJobPost.EmployerId = existingJobPost.EmployerId;

            // Update only editable fields
            existingJobPost.Title = updatedJobPost.Title;
            existingJobPost.Description = updatedJobPost.Description;
            existingJobPost.SalaryRange = updatedJobPost.SalaryRange;
            existingJobPost.Location = updatedJobPost.Location;
            existingJobPost.JobType = updatedJobPost.JobType;
            existingJobPost.ExpirationDate = updatedJobPost.ExpirationDate;
            existingJobPost.CompanyName = updatedJobPost.CompanyName; // Preserved

            await _context.SaveChangesAsync();

            if (isAdmin)
            {
                return RedirectToAction(nameof(PublicList));
            }
            return RedirectToAction(nameof(Index));
        }




        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var jobPost = await _context.JobPosts
                .FirstOrDefaultAsync(m => m.Id == id);

            if (jobPost == null) return NotFound();

            // Check access
            var isAdmin = User.IsInRole("Admin");
            var userId = _userManager.GetUserId(User);

            if (!isAdmin && jobPost.EmployerId != userId)
                return Unauthorized();

            return View(jobPost);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Employer,Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jobPost = await _context.JobPosts.FindAsync(id);

            if (jobPost != null)
            {
             var isAdmin = User.IsInRole("Admin");
                var userId = _userManager.GetUserId(User);

                if (isAdmin || jobPost.EmployerId == userId)
                {
                    _context.JobPosts.Remove(jobPost);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    return Unauthorized();
                }
            
            }


            return RedirectToAction(nameof(Index));
        }


        // ✅ Public: Job Listings
        [AllowAnonymous]
        public async Task<IActionResult> PublicList(string searchString, string location, string jobType)
        {
            var jobs = from j in _context.JobPosts.Include(j => j.Employer)
                       where j.ExpirationDate > DateTime.Now
                       select j;

            if (!string.IsNullOrEmpty(searchString))
            {
                jobs = jobs.Where(j => j.Title.Contains(searchString) || j.Description.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(location))
            {
                jobs = jobs.Where(j => j.Location.Contains(location));
            }

            if (!string.IsNullOrEmpty(jobType))
            {
                jobs = jobs.Where(j => j.JobType == jobType);
            }

            return View(await jobs.ToListAsync());
        }

        // ✅ Public: Job Details
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            if (_context.JobPosts == null)
            {
                return NotFound();
            }

            var jobPost = await _context.JobPosts
                .Include(j => j.Employer)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (jobPost == null)
            {
                return NotFound();
            }

            return View(jobPost);
        }
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> MyJobs()
        {
            var userId = _userManager.GetUserId(User);
            var jobs = await _context.JobPosts
                .Where(j => j.EmployerId == userId)
                .ToListAsync();

            return View("Index", jobs); // ✅ Reuses Index.cshtml to show job list
        }

    }
}
