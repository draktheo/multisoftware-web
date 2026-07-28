using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MultiSoftwareWeb.Controllers
{
    [Authorize] 
    public class EmployeeController : Controller
    {
        public IActionResult Tools()
        {
            var role = HttpContext.Session.GetString("RequestedRole");

            if (role != "Employee" && role != "Admin")
            {
                return Unauthorized();
            }

            return View();
        }
    }
}
