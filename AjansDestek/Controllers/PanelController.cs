using AjansDestek.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using AjansDestek.Models;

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
        }                    

        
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

        public async Task<IActionResult> Detay(int id)
        {
            var talep = await _db.TeklifTalepleri
                .Include(t => t.Notlar.OrderByDescending(n => n.Tarih))
                .FirstOrDefaultAsync(t => t.Id == id);

            if (talep == null)
            {
                return NotFound();
            }

            return View(talep);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NotEkle(int id, string? metin)
        {
            var talep = await _db.TeklifTalepleri.FindAsync(id);

            if (talep == null)
            {
                return NotFound();
            }

            metin = metin?.Trim();

            if (!string.IsNullOrEmpty(metin) && metin.Length <= 500)
            {
                _db.TalepNotlari.Add(new TalepNotu { TeklifTalebiId = id, Metin = metin });
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Detay), new { id });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TeslimGuncelle(int id, DateTime? teslimTarihi)
        {
            var talep = await _db.TeklifTalepleri.FindAsync(id);

            if (talep == null)
            {
                return NotFound();
            }
            if (teslimTarihi != null && teslimTarihi.Value.Date <= DateTime.Today)
            {
                TempData["TarihHata"] = "Teslim tarihi bugünden sonra olmalı.";
                return RedirectToAction(nameof(Detay), new { id });
            }
            talep.TeslimTarihi = teslimTarihi;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Detay), new { id });
        }
    }                           
}                               