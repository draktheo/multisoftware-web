using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MultiSoftwareWeb.Controllers
{
    [Authorize] 
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("RequestedRole"); 

            if (role != "Admin")
            {
                return Unauthorized();
            }

            return View();
        }
    }
}
