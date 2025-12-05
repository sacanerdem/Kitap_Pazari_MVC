using System.Linq;
using System.Web.Mvc;
using KitapPazari2.Models;

namespace KitapPazari2.Controllers
{
    [Authorize(Roles = "A")]
    public class DeleteController : Controller
    {
        private KITAPPAZARIEntities db = new KITAPPAZARIEntities();

        public ActionResult Index()
        {
            var kitaplar = db.KITAPs.Include("KATEGORI").Include("YAYINEVI").Include("YAZAR").ToList();
            return View(kitaplar);
        }

        [HttpPost]
        public ActionResult DeleteConfirmed(int kitapID)
        {
            var kitap = db.KITAPs.Find(kitapID);
            if (kitap != null)
            {
                var kitapSaticiList = db.KITAPSATICIs.Where(ks => ks.kitapID == kitapID).ToList();
                foreach (var kitapSatici in kitapSaticiList)
                {
                    db.KITAPSATICIs.Remove(kitapSatici);
                }

                db.KITAPs.Remove(kitap);
                db.SaveChanges();
                return Json(new { success = true, redirectUrl = Url.Action("Index", "Home") });
            }

            return Json(new { success = false });
        }
    }
}
