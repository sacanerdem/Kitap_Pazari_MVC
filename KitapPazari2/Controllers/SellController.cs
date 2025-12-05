using System.Linq;
using System.Web.Mvc;
using KitapPazari2.Models;
using System.IO;
using System.Web;

namespace KitapPazari2.Controllers
{
    [Authorize(Roles = "S,A")]
    public class SellController : Controller
    {
        private KITAPPAZARIEntities db = new KITAPPAZARIEntities();

        public ActionResult Index()
        {
            ViewBag.Kategoriler = new SelectList(db.KATEGORIs, "kategoriID", "kategoriAdi");
            ViewBag.Yayinevleri = new SelectList(db.YAYINEVIs, "yayineviID", "yayineviAdi");
            var yazarlar = db.YAZARs.Select(y => new { y.yazarID, yazarAdiSoyadi = y.yazarAdi + " " + y.yazarSoyad }).ToList();
            ViewBag.Yazarlar = new SelectList(yazarlar, "yazarID", "yazarAdiSoyadi");
            return View();
        }

        [HttpPost]
        public ActionResult Create(KITAP kitap, HttpPostedFileBase kitapResmiDosya)
        {
            if (kitapResmiDosya != null && kitapResmiDosya.ContentLength > 0)
            {
                // Dosya adı oluşturma
                string fileName = Path.GetFileName(kitapResmiDosya.FileName);

                // Yolu belirleme
                string path = Path.Combine(Server.MapPath("~/Content/Images"), fileName);

                // Dosyayı kaydetme
                kitapResmiDosya.SaveAs(path);

                // Veritabanında dosya yolunu kaydetme
                kitap.kitapResmi = "/Content/Images/" + fileName;
            }

            if (ModelState.IsValid)
            {
                db.KITAPs.Add(kitap);
                db.SaveChanges();

                // Satıcı bilgilerini al ve KITAPSATICI tablosuna ekle
                var kullaniciAdi = User.Identity.Name;
                var satici = db.SATICIs.Include("KULLANICI").FirstOrDefault(s => s.KULLANICI.kKullaniciAdi == kullaniciAdi);

                if (satici != null)
                {
                    var kitapSatici = new KITAPSATICI
                    {
                        kitapID = kitap.kitapID,
                        saticiID = satici.saticiID
                    };
                    db.KITAPSATICIs.Add(kitapSatici);
                    db.SaveChanges();
                }

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Kategoriler = new SelectList(db.KATEGORIs, "kategoriID", "kategoriAdi");
            ViewBag.Yayinevleri = new SelectList(db.YAYINEVIs, "yayineviID", "yayineviAdi");
            var yazarlar = db.YAZARs.Select(y => new { y.yazarID, yazarAdiSoyadi = y.yazarAdi + " " + y.yazarSoyad }).ToList();
            ViewBag.Yazarlar = new SelectList(yazarlar, "yazarID", "yazarAdiSoyadi");

            return View("Index", kitap);
        }
    }
}
