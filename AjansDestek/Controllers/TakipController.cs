using AjansDestek.Data;
using AjansDestek.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AjansDestek.Controllers
{
    public class TakipController : Controller
    {
        private readonly UygulamaDbContext _db;

        public TakipController(UygulamaDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? kod)
        {
            var sonuc = new List<TeklifTalebi>();

            if (!string.IsNullOrWhiteSpace(kod))
            {
                var aranan = kod.Trim().ToUpperInvariant();
                sonuc = await _db.TeklifTalepleri
                    .Where(t => t.TakipKodu == aranan)
                    .ToListAsync();
                ViewData["Arandi"] = true;
            }

            return View(sonuc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Bul(string? eposta, string? telefon)
        {
            var sonuc = new List<TeklifTalebi>();

            if (!string.IsNullOrWhiteSpace(eposta) && !string.IsNullOrWhiteSpace(telefon))
            {
                var mail = eposta.Trim();
                var tel = telefon.Replace(" ", "");
                sonuc = await _db.TeklifTalepleri
                    .Where(t => t.Eposta == mail && t.Telefon != null
                                && t.Telefon.Replace(" ", "") == tel)
                    .OrderByDescending(t => t.OlusturmaTarihi)
                    .ToListAsync();
            }

            ViewData["Arandi"] = true;
            return View("Index", sonuc);
        }
    }
}