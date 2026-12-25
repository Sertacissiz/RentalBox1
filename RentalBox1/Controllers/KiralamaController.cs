using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalBox1.Data;
using RentalBox1.Models;
using System.IO;

namespace RentalBox1.Controllers
{
    [Authorize(Roles = "User")]
    public class KiralamaController : Controller
    {
        private readonly UygulamaDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public KiralamaController(
            UygulamaDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int aracId)
        {
            var arac = await _context.Araclar
                .FirstOrDefaultAsync(a => a.Id == aracId && a.MusaitMi);

            if (arac == null)
                return NotFound();

            return View(arac);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int aracId,
            DateTime baslangicTarihi,
            DateTime bitisTarihi)
        {
            var arac = await _context.Araclar
                .FirstOrDefaultAsync(a => a.Id == aracId && a.MusaitMi);

            if (arac == null)
                return NotFound();

            if (baslangicTarihi.Date < DateTime.Today ||
                bitisTarihi.Date <= baslangicTarihi.Date)
            {
                ModelState.AddModelError("", "Tarihleri kontrol ediniz.");

                return View(arac);
            }

            var cakisma = await _context.Kiralamalar.AnyAsync(k => !k.IsDeleted &&
        k.AracId == aracId &&
                (
                    k.KiralamaDurumu!.Ad == "Beklemede" ||
                    k.KiralamaDurumu.Ad == "Ehliyet Bekleniyor" ||
                    k.KiralamaDurumu.Ad == "Ehliyet İncelemede" ||
                    k.KiralamaDurumu.Ad == "Onaylandı"
                ) &&
                baslangicTarihi.Date < k.BitisTarihi &&
                bitisTarihi.Date > k.BaslangicTarihi);

            if (cakisma)
            {
                ModelState.AddModelError(
                    "",
                    "Bu araç seçtiğiniz tarihlerde uygun değil.");

                return View(arac);
            }

            var beklemede = await _context.KiralamaDurumlari
                .FirstAsync(d => d.Ad == "Beklemede");

            var gunSayisi = (bitisTarihi.Date - baslangicTarihi.Date).Days;

            var kiralama = new Kiralama
            {
                KullaniciId = _userManager.GetUserId(User)!,
                AracId = aracId,
                BaslangicTarihi = baslangicTarihi.Date,
                BitisTarihi = bitisTarihi.Date,
                ToplamFiyat = gunSayisi * arac.GunlukFiyat,
                KiralamaDurumuId = beklemede.Id,
                TalepTarihi = DateTime.Now
            };

            _context.Kiralamalar.Add(kiralama);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyRentals));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadLicense(int id, IFormFile ehliyet)
        {
            var userId = _userManager.GetUserId(User);

            var kiralama = await _context.Kiralamalar
                .Include(k => k.KiralamaDurumu)
                .FirstOrDefaultAsync(k =>
                    k.Id == id && k.KullaniciId == userId);

            if (kiralama == null)
                return NotFound();

            if (kiralama.KiralamaDurumu?.Ad != "Ehliyet Bekleniyor")
            {
                TempData["Mesaj"] = "Bu kiralama için ehliyet yüklenemez.";
                return RedirectToAction(nameof(MyRentals));
            }

            if (ehliyet == null || ehliyet.Length == 0)
            {
                TempData["Mesaj"] = "Lütfen ehliyet belgesi seçin.";
                return RedirectToAction(nameof(MyRentals));
            }

            if (ehliyet.Length > 5 * 1024 * 1024)
            {
                TempData["Mesaj"] = "Dosya boyutu en fazla 5 MB olabilir.";
                return RedirectToAction(nameof(MyRentals));
            }

            var uzanti = Path.GetExtension(ehliyet.FileName).ToLowerInvariant();

            var izinVerilenUzantilar = new[] { ".jpg", ".jpeg", ".png", ".pdf" };

            if (!izinVerilenUzantilar.Contains(uzanti))
            {
                TempData["Mesaj"] = "Sadece JPG, PNG ve PDF dosyaları yükleyebilirsiniz.";
                return RedirectToAction(nameof(MyRentals));
            }

            var klasor = Path.Combine(
                Directory.GetCurrentDirectory(),
                "PrivateUploads",
                "Ehliyetler");

            Directory.CreateDirectory(klasor);

            var dosyaAdi = Guid.NewGuid().ToString() + uzanti;
            var dosyaYolu = Path.Combine(klasor, dosyaAdi);

            using (var stream = new FileStream(dosyaYolu, FileMode.Create))
            {
                await ehliyet.CopyToAsync(stream);
            }

            kiralama.EhliyetDosyaYolu = dosyaAdi;

            var incelemede = await _context.KiralamaDurumlari
                .FirstOrDefaultAsync(d => d.Ad == "Ehliyet İncelemede");

            if (incelemede == null)
                return BadRequest("Ehliyet İncelemede durumu bulunamadı.");

            kiralama.KiralamaDurumuId = incelemede.Id;

            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Ehliyet belgeniz başarıyla yüklendi.";

            return RedirectToAction(nameof(MyRentals));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);

            var kiralama = await _context.Kiralamalar
                .FirstOrDefaultAsync(k =>
                    k.Id == id &&
                    k.KullaniciId == userId &&
                    !k.IsDeleted);

            if (kiralama == null)
                return NotFound();

            kiralama.IsDeleted = true;
            kiralama.DeletedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Kiralama talebiniz çöp kutusuna taşındı.";

            return RedirectToAction(nameof(MyRentals));
        }
        public async Task<IActionResult> Deleted()
        {
            var userId = _userManager.GetUserId(User);

            var silinenKiralamalar = await _context.Kiralamalar
                .Include(k => k.Arac)
                .Include(k => k.KiralamaDurumu)
                .Where(k => k.KullaniciId == userId && k.IsDeleted)
                .OrderByDescending(k => k.DeletedAt)
                .ToListAsync();

            return View(silinenKiralamalar);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var userId = _userManager.GetUserId(User);

            var kiralama = await _context.Kiralamalar
                .FirstOrDefaultAsync(k =>
                    k.Id == id &&
                    k.KullaniciId == userId &&
                    k.IsDeleted);

            if (kiralama == null)
                return NotFound();

            kiralama.IsDeleted = false;
            kiralama.DeletedAt = null;

            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Kiralama talebiniz geri yüklendi.";

            return RedirectToAction(nameof(Deleted));
        }
        public async Task<IActionResult> MyRentals(
    string arama,
    int? durumId,
    DateTime? baslangicTarihi,
    DateTime? bitisTarihi,
    string siralama,
    int sayfa = 1)
        {
            var userId = _userManager.GetUserId(User);

            var sorgu = _context.Kiralamalar
            .Include(k => k.Arac)
            .Include(k => k.KiralamaDurumu)
            .Where(k => k.KullaniciId == userId && !k.IsDeleted)
            .AsQueryable();

            // Araç marka ve model araması
            if (!string.IsNullOrWhiteSpace(arama))
            {
                sorgu = sorgu.Where(k =>
                    k.Arac!.Marka.Contains(arama) ||
                    k.Arac.Model.Contains(arama));
            }

            // Durum filtresi
            if (durumId.HasValue)
            {
                sorgu = sorgu.Where(k =>
                    k.KiralamaDurumuId == durumId.Value);
            }

            // Başlangıç tarihi filtresi
            if (baslangicTarihi.HasValue)
            {
                sorgu = sorgu.Where(k =>
                    k.BaslangicTarihi >= baslangicTarihi.Value);
            }

            // Bitiş tarihi filtresi
            if (bitisTarihi.HasValue)
            {
                sorgu = sorgu.Where(k =>
                    k.BitisTarihi <= bitisTarihi.Value);
            }

            // Toplam kayıt sayısı
            var toplamKayit = await sorgu.CountAsync();

            // Sıralama
            switch (siralama)
            {
                case "eski":
                    sorgu = sorgu.OrderBy(k => k.TalepTarihi);
                    break;

                case "fiyatArtan":
                    sorgu = sorgu.OrderBy(k => k.ToplamFiyat);
                    break;

                case "fiyatAzalan":
                    sorgu = sorgu.OrderByDescending(k => k.ToplamFiyat);
                    break;

                case "baslangic":
                    sorgu = sorgu.OrderBy(k => k.BaslangicTarihi);
                    break;

                default:
                    sorgu = sorgu.OrderByDescending(k => k.TalepTarihi);
                    break;
            }

            // Sayfalama
            int sayfaBoyutu = 6;
            int toplamSayfa = (int)Math.Ceiling(toplamKayit / (double)sayfaBoyutu);

            if (toplamSayfa == 0)
                toplamSayfa = 1;

            sayfa = Math.Clamp(sayfa, 1, toplamSayfa);

            var kiralamalar = await sorgu
                .Skip((sayfa - 1) * sayfaBoyutu)
                .Take(sayfaBoyutu)
                .ToListAsync();

            // Filtreleme listeleri
            ViewBag.Durumlar = await _context.KiralamaDurumlari.ToListAsync();

            ViewBag.Arama = arama;
            ViewBag.DurumId = durumId;
            ViewBag.BaslangicTarihi = baslangicTarihi;
            ViewBag.BitisTarihi = bitisTarihi;
            ViewBag.Siralama = siralama;

            ViewBag.SonucSayisi = toplamKayit;
            ViewBag.MevcutSayfa = sayfa;
            ViewBag.ToplamSayfa = toplamSayfa;

            return View(kiralamalar);
        }
    }
}