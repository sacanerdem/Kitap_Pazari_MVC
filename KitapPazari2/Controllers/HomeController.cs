using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using KitapPazari2.Models;

namespace KitapPazari2.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private KITAPPAZARIEntities db = new KITAPPAZARIEntities();

        [AllowAnonymous]
        public ActionResult Index()
        {
            ViewBag.Title = "Anasayfa";
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Giris()
        {
            ViewBag.Title = "Giriş sayfası";
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult Giris(KULLANICI k)
        {
            KULLANICI u = db.KULLANICIs.FirstOrDefault(x => x.kKullaniciAdi == k.kKullaniciAdi && x.kSifre == k.kSifre);
            if (u != null)
            {
                FormsAuthentication.SetAuthCookie(u.kKullaniciAdi, false);
                Session["KullaniciAdi"] = u.kKullaniciAdi;
                Session["Rol"] = u.rol;
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.HataMesaji = "Geçersiz kullanıcı adı veya şifre.";
                return View();
            }
        }

        public ActionResult Cikis()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Giris", "Home");
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Kayitol()
        {
            ViewBag.Title = "Kayıt Ol";
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult Kayitol(KULLANICI k)
        {
            if (ModelState.IsValid)
            {
                db.KULLANICIs.Add(k);
                db.SaveChanges();

                // Kullanıcı rolüne göre ilgili tabloya ekleme yap
                if (k.rol == "S")
                {
                    SATICI satici = new SATICI
                    {
                        kID = k.kID
                    };
                    db.SATICIs.Add(satici);
                }
                else if (k.rol == "M")
                {
                    MUSTERI musteri = new MUSTERI
                    {
                        kID = k.kID
                    };
                    db.MUSTERIs.Add(musteri);
                }

                db.SaveChanges();
                return RedirectToAction("Giris", "Home");
            }
            return View(k);
        }
    }
}
