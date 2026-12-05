using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace AjansDestek.Controllers
{
    public class HesapController : Controller
    {
        private readonly IConfiguration _ayarlar;

        public HesapController(IConfiguration ayarlar)
        {
            _ayarlar = ayarlar;
        }

        [HttpGet]
        public IActionResult Giris()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(string kullaniciAdi, string sifre)
        {
            var dogruAd = _ayarlar["Yonetici:KullaniciAdi"];
            var dogruSifre = _ayarlar["Yonetici:Sifre"];

            if (string.IsNullOrEmpty(dogruSifre) ||
                kullaniciAdi != dogruAd || sifre != dogruSifre)
            {
                ViewData["Hata"] = "Kullanıcı adı veya şifre hatalı.";
                return View();
            }

            var bilgiler = new List<Claim> { new Claim(ClaimTypes.Name, kullaniciAdi) };
            var kimlik = new ClaimsIdentity(bilgiler, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(kimlik));

            return RedirectToAction("Index", "Panel");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Giris));
        }
    }
}