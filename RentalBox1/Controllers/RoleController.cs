using Microsoft.AspNetCore.Mvc;

namespace RentalBox1.Controllers
{
    public class RoleController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
