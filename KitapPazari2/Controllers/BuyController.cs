using System.Linq;
using System.Web.Mvc;
using KitapPazari2.Models;

namespace KitapPazari2.Controllers
{
    [Authorize(Roles = "M")]
    public class BuyController : Controller
    {
        private KITAPPAZARIEntities db = new KITAPPAZARIEntities();

        public ActionResult Index()
        {
            ViewBag.Title = "Kitap Satın Al";
            ViewBag.SepetCount = db.SEPETs.Count();
            var books = db.KITAPs.ToList();
            return View(books);
        }

        public ActionResult GetBookDetails(int id)
        {
            var kitap = db.KITAPs.Find(id);
            if (kitap == null)
            {
                return HttpNotFound();
            }

            var yazar = db.YAZARs.Find(kitap.yazarID);
            var yayinevi = db.YAYINEVIs.Find(kitap.yayineviID);
            var kitapSatici = db.KITAPSATICIs.FirstOrDefault(ks => ks.kitapID == kitap.kitapID);
            var satici = db.SATICIs.FirstOrDefault(s => s.saticiID == kitapSatici.saticiID);
            var kullanici = db.KULLANICIs.FirstOrDefault(k => k.kID == satici.kID);

            var kitapDetail = new
            {
                kitapID = kitap.kitapID,
                kitapAdi = kitap.kitapAdi,
                fiyat = kitap.fiyat,
                sayfaSayisi = kitap.sayfaSayisi,
                basımYili = kitap.basımYili,
                kitapResmi = kitap.kitapResmi,
                yayineviAdi = yayinevi?.yayineviAdi,
                yazarAdi = $"{yazar?.yazarAdi} {yazar?.yazarSoyad}",
                saticiAdi = kullanici != null ? $"{kullanici.kAdi} {kullanici.kSoyad}" : "Bilinmiyor"
            };

            return Json(kitapDetail, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddToCart(int id)
        {
            var kitap = db.KITAPs.Find(id);

            if (kitap != null)
            {
                var kullaniciAdi = User.Identity.Name;
                var musteri = db.MUSTERIs.Include("KULLANICI").FirstOrDefault(m => m.KULLANICI.kKullaniciAdi == kullaniciAdi);

                if (musteri != null)
                {
                    var sepetItem = new SEPET
                    {
                        kitapID = kitap.kitapID,
                        musteriID = musteri.musteriID
                    };

                    db.SEPETs.Add(sepetItem);
                    db.SaveChanges();
                }
            }

            return RedirectToAction("Index");
        }
    }
}
