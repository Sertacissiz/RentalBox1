using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentalBox1.Data;
using RentalBox1.Models;

namespace RentalBox1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminAracController : Controller
    {
        private readonly UygulamaDbContext _context;

        public AdminAracController(UygulamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
     string arama,
     int? yakitTuruId,
     int? vitesTuruId,
     int? kasaTipiId,
     decimal? minFiyat,
     decimal? maxFiyat,
     bool? musaitMi,
     string siralama,
     int sayfa = 1)
        {
            var sorgu = _context.Araclar
    .Where(a => !a.IsDeleted)
    .Include(a => a.YakitTuru)
    .Include(a => a.VitesTuru)
    .Include(a => a.KasaTipi)
    .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                sorgu = sorgu.Where(a =>
                    a.Marka.Contains(arama) ||
                    a.Model.Contains(arama));
            }

            if (yakitTuruId.HasValue)
                sorgu = sorgu.Where(a => a.YakitTuruId == yakitTuruId.Value);

            if (vitesTuruId.HasValue)
                sorgu = sorgu.Where(a => a.VitesTuruId == vitesTuruId.Value);

            if (kasaTipiId.HasValue)
                sorgu = sorgu.Where(a => a.KasaTipiId == kasaTipiId.Value);

            if (minFiyat.HasValue)
                sorgu = sorgu.Where(a => a.GunlukFiyat >= minFiyat.Value);

            if (maxFiyat.HasValue)
                sorgu = sorgu.Where(a => a.GunlukFiyat <= maxFiyat.Value);

            if (musaitMi.HasValue)
                sorgu = sorgu.Where(a => a.MusaitMi == musaitMi.Value);

            // Toplam kayıt sayısı
            var toplamKayit = await sorgu.CountAsync();

            // Sıralama
            sorgu = siralama switch
            {
                "fiyatArtan" => sorgu.OrderBy(a => a.GunlukFiyat),
                "fiyatAzalan" => sorgu.OrderByDescending(a => a.GunlukFiyat),
                "yeniModel" => sorgu.OrderByDescending(a => a.ModelYili),
                "eskiModel" => sorgu.OrderBy(a => a.ModelYili),
                "marka" => sorgu.OrderBy(a => a.Marka),
                _ => sorgu.OrderBy(a => a.Marka)
            };

            // Sayfalama
            const int sayfaBoyutu = 6;

            var toplamSayfa = (int)Math.Ceiling(
                toplamKayit / (double)sayfaBoyutu);

            sayfa = Math.Max(1, sayfa);

            if (toplamSayfa > 0 && sayfa > toplamSayfa)
                sayfa = toplamSayfa;

            ViewBag.MevcutSayfa = sayfa;
            ViewBag.ToplamSayfa = toplamSayfa;
            ViewBag.SonucSayisi = toplamKayit;

            // Filtreleme listeleri
            ViewBag.YakitTurleri = new SelectList(
                await _context.YakitTurleri.ToListAsync(),
                "Id", "Ad", yakitTuruId);

            ViewBag.VitesTurleri = new SelectList(
                await _context.VitesTurleri.ToListAsync(),
                "Id", "Ad", vitesTuruId);

            ViewBag.KasaTipleri = new SelectList(
                await _context.KasaTipleri.ToListAsync(),
                "Id", "Ad", kasaTipiId);

            // Filtreleri ve sıralamayı koru
            ViewBag.Arama = arama;
            ViewBag.YakitTuruId = yakitTuruId;
            ViewBag.VitesTuruId = vitesTuruId;
            ViewBag.KasaTipiId = kasaTipiId;
            ViewBag.MinFiyat = minFiyat;
            ViewBag.MaxFiyat = maxFiyat;
            ViewBag.MusaitMi = musaitMi;
            ViewBag.Siralama = siralama;

            var araclar = await sorgu
                .Skip((sayfa - 1) * sayfaBoyutu)
                .Take(sayfaBoyutu)
                .ToListAsync();


            return View(araclar);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await ListeleriDoldur();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AracBilgileri arac)
        {
            if (ModelState.IsValid)
            {
                _context.Araclar.Add(arac);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await ListeleriDoldur();
            return View(arac);
        }

        private async Task ListeleriDoldur()
        {
            ViewBag.YakitTurleri = new SelectList(
                await _context.YakitTurleri.ToListAsync(),
                "Id", "Ad");

            ViewBag.VitesTurleri = new SelectList(
                await _context.VitesTurleri.ToListAsync(),
                "Id", "Ad");

            ViewBag.KasaTipleri = new SelectList(
                await _context.KasaTipleri.ToListAsync(),
                "Id", "Ad");
        }
        // ARAÇ DÜZENLEME
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var arac = await _context.Araclar
    .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);

            if (arac == null)
                return NotFound();

            await ListeleriDoldur();

            return View(arac);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AracBilgileri arac)
        {
            if (id != arac.Id)
                return NotFound();

            var mevcutArac = await _context.Araclar
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);

            if (mevcutArac == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                mevcutArac.Marka = arac.Marka;
                mevcutArac.Model = arac.Model;
                mevcutArac.ModelYili = arac.ModelYili;
                mevcutArac.Plaka = arac.Plaka;
                mevcutArac.GunlukFiyat = arac.GunlukFiyat;
                mevcutArac.MusaitMi = arac.MusaitMi;
                mevcutArac.YakitTuruId = arac.YakitTuruId;
                mevcutArac.VitesTuruId = arac.VitesTuruId;
                mevcutArac.KasaTipiId = arac.KasaTipiId;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await ListeleriDoldur();

            return View(arac);
        }


        // ARAÇ SİLME
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var arac = await _context.Araclar
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);

            if (arac == null)
                return NotFound();

            return View(arac);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var arac = await _context.Araclar
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);

            if (arac == null)
                return NotFound();

            arac.IsDeleted = true;
            arac.DeletedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        // ÇÖP KUTUSU
        [HttpGet]
        public async Task<IActionResult> Deleted()
        {
            var silinenAraclar = await _context.Araclar
                .Where(a => a.IsDeleted)
                .Include(a => a.YakitTuru)
                .Include(a => a.VitesTuru)
                .Include(a => a.KasaTipi)
                .OrderByDescending(a => a.DeletedAt)
                .ToListAsync();

            return View(silinenAraclar);
        }

        // ARAÇ GERİ YÜKLEME
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var arac = await _context.Araclar
                .FirstOrDefaultAsync(a => a.Id == id && a.IsDeleted);

            if (arac == null)
                return NotFound();

            arac.IsDeleted = false;
            arac.DeletedAt = null;

            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Araç başarıyla geri yüklendi.";

            return RedirectToAction(nameof(Deleted));
        }
    }

}