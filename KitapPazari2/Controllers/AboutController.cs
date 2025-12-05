using System.Web.Mvc;

namespace KitapPazari2.Controllers
{
    [AllowAnonymous]
    public class AboutController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Hakkımızda";
            return View();
        }
    }
}
