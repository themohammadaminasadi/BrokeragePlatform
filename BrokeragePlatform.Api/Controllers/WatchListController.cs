using Microsoft.AspNetCore.Mvc;

namespace BrokeragePlatform.Api.Controllers
{
    public class WatchListController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
