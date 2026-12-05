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

        public async Task<IActionResult> Index()
        {
            var talepler = await _db.TeklifTalepleri
                .OrderByDescending(t => t.OlusturmaTarihi)
                .ToListAsync();

            return View(talepler);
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
    }
}