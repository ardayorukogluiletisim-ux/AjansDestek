using AjansDestek.Data;
using AjansDestek.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace AjansDestek.Controllers
{
    public class TeklifController : Controller
    {
        private readonly UygulamaDbContext _db;

        public TeklifController(UygulamaDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Olustur()
        {
            return View(new TeklifTalebi());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Olustur(
            [Bind("AdSoyad,Eposta,Telefon,HizmetTuru,ButceAraligi,Aciklama")] TeklifTalebi talep)
        {
            if (!ModelState.IsValid)
            {
                return View(talep);
            }

            talep.TakipKodu = "AD-" + RandomNumberGenerator.GetString("ABCDEFGHJKLMNPQRSTUVWXYZ23456789", 8);
            _db.TeklifTalepleri.Add(talep);
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = $"Teşekkürler! Takip kodun: {talep.TakipKodu}. Bu kodu sakla.";
            return RedirectToAction(nameof(Olustur));
        }
    }
}