using Microsoft.AspNetCore.Mvc;

namespace AppControlVehiculos.Cliente.Controllers
{
    public class CondutoresController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
