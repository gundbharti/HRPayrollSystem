using Microsoft.AspNetCore.Mvc;

namespace HRPayroll.Web.Controllers
{
    public class PayrollController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
