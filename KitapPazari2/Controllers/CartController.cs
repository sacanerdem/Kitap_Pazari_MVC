using System;
using System.Linq;
using System.Web.Mvc;
using KitapPazari2.Models;

namespace KitapPazari2.Controllers
{
    [Authorize(Roles = "M")]
    public class CartController : Controller
    {
        private KITAPPAZARIEntities db = new KITAPPAZARIEntities();

        public ActionResult Index()
        {
            // Sepetteki ürünleri listele
            var sepetItems = db.SEPETs.Include("KITAP").ToList();

            // Toplam fiyatı hesapla
            decimal toplamFiyat = sepetItems.Sum(item => item.KITAP.fiyat);
            ViewBag.ToplamFiyat = toplamFiyat;

            return View(sepetItems);
        }

        [HttpPost]
        public ActionResult RemoveFromCart(int id)
        {
            var sepetItem = db.SEPETs.Find(id);
            if (sepetItem != null)
            {
                db.SEPETs.Remove(sepetItem);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult CreateOrder()
        {
            // Oturumdaki kullanıcıyı al
            var kullaniciAdi = User.Identity.Name;
            var musteri = db.MUSTERIs.Include("KULLANICI").FirstOrDefault(m => m.KULLANICI.kKullaniciAdi == kullaniciAdi);

            if (musteri != null)
            {
                var sepetItems = db.SEPETs.Include("KITAP").Where(s => s.musteriID == musteri.musteriID).ToList();
                if (sepetItems.Count > 0)
                {
                    // Yeni sipariş oluştur
                    var yeniSiparis = new SIPARI
                    {
                        musteriID = musteri.musteriID,
                        siparisTarih = DateTime.Now,
                        tutar = sepetItems.Sum(item => item.KITAP.fiyat)
                    };

                    db.SIPARIS.Add(yeniSiparis);
                    db.SaveChanges();

                    // Sepet öğelerini temizle
                    db.SEPETs.RemoveRange(sepetItems);
                    db.SaveChanges();
                }
            }

            return RedirectToAction("Index");
        }

        public ActionResult GetOrders()
        {
            // Oturumdaki kullanıcıyı al
            var kullaniciAdi = User.Identity.Name;
            var musteri = db.MUSTERIs.Include("KULLANICI").FirstOrDefault(m => m.KULLANICI.kKullaniciAdi == kullaniciAdi);

            if (musteri != null)
            {
                var siparisler = db.SIPARIS
                    .Where(s => s.musteriID == musteri.musteriID)
                    .Select(s => new
                    {
                        s.siparisID,
                        s.siparisTarih,
                        s.tutar
                    })
                    .ToList()
                    .Select(s => new
                    {
                        s.siparisID,
                        siparisTarih = s.siparisTarih?.ToString("dd MMMM yyyy HH:mm") ?? "Tarih yok",
                        s.tutar
                    })
                    .ToList();

                return Json(siparisler, JsonRequestBehavior.AllowGet);
            }

            return HttpNotFound();
        }


    }
}
