using AjansDestek.Models;
using Microsoft.AspNetCore.Mvc;

namespace AjansDestek.Controllers
{
    public class TeklifController : Controller
    {
        [HttpGet]
        public IActionResult Olustur()
        {
            return View(new TeklifTalebi());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Olustur(
            [Bind("AdSoyad,Eposta,Telefon,HizmetTuru,ButceAraligi,Aciklama")] TeklifTalebi talep)
        {
            if (!ModelState.IsValid)
            {
                return View(talep);
            }

            TempData["Mesaj"] = "Teşekkürler, form başarıyla gönderildi.";
            return RedirectToAction(nameof(Olustur));
        }
    }
}