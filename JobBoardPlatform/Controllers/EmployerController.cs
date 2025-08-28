using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoardPlatform.Controllers
{
    [Authorize(Roles = "Employer")]
    public class EmployerController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult PostJob()
        {
            return View();
        }
    }
}
