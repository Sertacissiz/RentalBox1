using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentalBox1.Data;

namespace RentalBox1.Controllers
{
    [Authorize]
    public class AracController : Controller
    {
        private readonly UygulamaDbContext _context;

        public AracController(UygulamaDbContext context)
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
                sorgu = sorgu.Where(a => a.YakitTuruId == yakitTuruId);

            if (vitesTuruId.HasValue)
                sorgu = sorgu.Where(a => a.VitesTuruId == vitesTuruId);

            if (kasaTipiId.HasValue)
                sorgu = sorgu.Where(a => a.KasaTipiId == kasaTipiId);

            if (minFiyat.HasValue)
                sorgu = sorgu.Where(a => a.GunlukFiyat >= minFiyat);

            if (maxFiyat.HasValue)
                sorgu = sorgu.Where(a => a.GunlukFiyat <= maxFiyat);

            if (musaitMi.HasValue)
                sorgu = sorgu.Where(a => a.MusaitMi == musaitMi);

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
    }
}