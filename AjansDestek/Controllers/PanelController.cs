using AjansDestek.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace AjansDestek.Controllers
{
    [Authorize]
    public class PanelController : Controller
    {
        private readonly UygulamaDbContext _db;

        public PanelController(UygulamaDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? ara, string? durum)
        {
            var sorgu = _db.TeklifTalepleri.AsQueryable();

            if (!string.IsNullOrWhiteSpace(ara))
            {
                var metin = ara.Trim();
                sorgu = sorgu.Where(t => t.AdSoyad.Contains(metin)
                                      || t.Eposta.Contains(metin)
                                      || (t.TakipKodu != null && t.TakipKodu.Contains(metin)));
            }

            if (!string.IsNullOrEmpty(durum))
            {
                sorgu = sorgu.Where(t => t.Durum == durum);
            }

            ViewData["Ara"] = ara;
            ViewData["Durum"] = durum;
            ViewData["sayilar"] = await _db.TeklifTalepleri
                .GroupBy(t => t.Durum)
                .Select(g => new { g.Key, Adet = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Adet);

            return View(await sorgu.OrderByDescending(t => t.OlusturmaTarihi).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var talep = await _db.TeklifTalepleri.FindAsync(id);

            if (talep == null)
            {
                return NotFound();
            }

            _db.TeklifTalepleri.Remove(talep);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }                       // Sil metodu burada bitiyor

        // ↓↓↓ BURAYA EKLE ↓↓↓
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumGuncelle(int id, string durum)
        {
            string[] gecerli = { "Yeni", "Yapılıyor", "Onayda", "Bitti" };
            var talep = await _db.TeklifTalepleri.FindAsync(id);

            if (talep == null || !gecerli.Contains(durum))
            {
                return NotFound();
            }

            talep.Durum = durum;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
       

    }                           
}                               