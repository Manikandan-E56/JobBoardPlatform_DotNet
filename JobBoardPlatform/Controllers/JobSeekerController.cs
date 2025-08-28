using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoardPlatform.Controllers
{
    [Authorize(Roles = "JobSeeker")]
    public class JobSeekerController : Controller
    {
        public IActionResult ViewJobs()
        {
            return View();
        }

        public IActionResult Apply(int jobId)
        {
            return View();
        }
    }
}
