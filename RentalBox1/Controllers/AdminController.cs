using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalBox1.Data;
using RentalBox1.Models;
using RentalBox1.ViewModels;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RentalBox1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UygulamaDbContext _context;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            UygulamaDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Users(
    string arama,
    string rol,
    int sayfa = 1)
        {
            var sorgu = _userManager.Users.AsQueryable();

            // Ad, soyad veya e-posta ile arama
            if (!string.IsNullOrWhiteSpace(arama))
            {
                sorgu = sorgu.Where(u =>
                    u.Ad.Contains(arama) ||
                    u.Soyad.Contains(arama) ||
                    (u.Email != null && u.Email.Contains(arama)));
            }

            // Role göre filtreleme
            if (!string.IsNullOrWhiteSpace(rol))
            {
                var rolKullanicilari = await _userManager.GetUsersInRoleAsync(rol);
                var kullaniciIdleri = rolKullanicilari.Select(u => u.Id).ToList();

                sorgu = sorgu.Where(u => kullaniciIdleri.Contains(u.Id));
            }

            // Toplam kullanıcı sayısı
            var toplamKayit = await sorgu.CountAsync();

            // Sayfalama ayarları
            int sayfaBoyutu = 6;

            int toplamSayfa = (int)Math.Ceiling(
                toplamKayit / (double)sayfaBoyutu);

            if (toplamSayfa == 0)
                toplamSayfa = 1;

            sayfa = Math.Clamp(sayfa, 1, toplamSayfa);

            // Sayfalama bilgileri
            ViewBag.MevcutSayfa = sayfa;
            ViewBag.ToplamSayfa = toplamSayfa;
            ViewBag.SonucSayisi = toplamKayit;

            // Filtreleri koru
            ViewBag.Arama = arama;
            ViewBag.Rol = rol;

            // Yalnızca seçilen sayfanın kullanıcılarını getir
            var users = await sorgu
                .OrderBy(u => u.Ad)
                .Skip((sayfa - 1) * sayfaBoyutu)
                .Take(sayfaBoyutu)
                .ToListAsync();

            var model = new List<UserRoleViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                model.Add(new UserRoleViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? "",
                    Ad = user.Ad,
                    Soyad = user.Soyad,
                    Rol = roles.FirstOrDefault() ?? "Rol yok"
                });
            }

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(
            string userId, string newRole)
        {
            if (newRole != "Admin" && newRole != "User")
                return BadRequest();

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            var currentUserId = _userManager.GetUserId(User);

            if (user.Id == currentUserId)
            {
                TempData["Mesaj"] = "Kendi rolünüzü değiştiremezsiniz.";
                return RedirectToAction("Users");
            }

            if (!await _roleManager.RoleExistsAsync(newRole))
                return BadRequest();

            // Başka bir Admin'in rolü değiştirilemez.
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                TempData["Mesaj"] = "Başka bir Admin'in rolünü değiştiremezsiniz.";
                return RedirectToAction("Users");
            }

            var oldRoles = await _userManager.GetRolesAsync(user);

            var result = await _userManager.RemoveFromRolesAsync(
                user, oldRoles);

            if (!result.Succeeded)
            {
                TempData["Mesaj"] = "Mevcut rol kaldırılamadı.";
                return RedirectToAction("Users");
            }

            var addResult = await _userManager.AddToRoleAsync(
                user, newRole);

            TempData["Mesaj"] = addResult.Succeeded
                ? "Kullanıcı rolü başarıyla değiştirildi."
                : "Rol değiştirilirken hata oluştu.";

            return RedirectToAction("Users");
        }


        // Kiralama taleplerini filtreleyerek listele
        public async Task<IActionResult> Rentals(
    string arama,
    int? durumId,
    DateTime? baslangicTarihi,
    DateTime? bitisTarihi,
    string siralama,
    int sayfa = 1)
        {
            var sorgu = _context.Kiralamalar
            .Include(k => k.Kullanici)
            .Include(k => k.Arac)
            .Include(k => k.KiralamaDurumu)
            .Where(k => !k.IsDeleted)
            .AsQueryable();

            // Arama filtresi
            if (!string.IsNullOrWhiteSpace(arama))
            {
                sorgu = sorgu.Where(k =>
                    k.Kullanici!.Ad.Contains(arama) ||
                    k.Kullanici.Soyad.Contains(arama) ||
                    k.Arac!.Marka.Contains(arama) ||
                    k.Arac.Model.Contains(arama));
            }

            // Durum filtresi
            if (durumId.HasValue)
            {
                sorgu = sorgu.Where(k => k.KiralamaDurumuId == durumId.Value);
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
            var toplamKayit = await sorgu.CountAsync();

            int sayfaBoyutu = 6;
            int toplamSayfa = (int)Math.Ceiling(toplamKayit / (double)sayfaBoyutu);

            if (toplamSayfa == 0)
                toplamSayfa = 1;

            sayfa = Math.Clamp(sayfa, 1, toplamSayfa);

            ViewBag.MevcutSayfa = sayfa;
            ViewBag.ToplamSayfa = toplamSayfa;
            ViewBag.SonucSayisi = toplamKayit;

            // Filtre değerlerini koru
            ViewBag.Arama = arama;
            ViewBag.DurumId = durumId;
            ViewBag.BaslangicTarihi = baslangicTarihi?.ToString("yyyy-MM-dd");
            ViewBag.BitisTarihi = bitisTarihi?.ToString("yyyy-MM-dd");
            ViewBag.Siralama = siralama;

            ViewBag.Durumlar = new SelectList(
                await _context.KiralamaDurumlari.ToListAsync(),
                "Id",
                "Ad",
                durumId
            );

            var kiralamalar = await sorgu
                .Skip((sayfa - 1) * sayfaBoyutu)
                .Take(sayfaBoyutu)
                .ToListAsync();

            return View(kiralamalar);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRental(int id)
        {
            var kiralama = await _context.Kiralamalar
                .FirstOrDefaultAsync(k => k.Id == id && !k.IsDeleted);

            if (kiralama == null)
            {
                return NotFound();
            }

            kiralama.IsDeleted = true;
            kiralama.DeletedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Kiralama kaydı çöp kutusuna taşındı.";

            return RedirectToAction(nameof(Rentals));
        }
        public async Task<IActionResult> DeletedRentals()
        {
            var silinenKiralamalar = await _context.Kiralamalar
                .Where(k => k.IsDeleted)
                .Include(k => k.Kullanici)
                .Include(k => k.Arac)
                .Include(k => k.KiralamaDurumu)
                .OrderByDescending(k => k.DeletedAt)
                .ToListAsync();

            return View(silinenKiralamalar);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreRental(int id)
        {
            var kiralama = await _context.Kiralamalar
                .FirstOrDefaultAsync(k => k.Id == id && k.IsDeleted);

            if (kiralama == null)
            {
                return NotFound();
            }

            kiralama.IsDeleted = false;
            kiralama.DeletedAt = null;

            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Kiralama kaydı başarıyla geri yüklendi.";

            return RedirectToAction(nameof(DeletedRentals));
        }
        // Kiralama talebini onayla
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var kiralama = await _context.Kiralamalar
    .Include(k => k.KiralamaDurumu)
    .FirstOrDefaultAsync(k => k.Id == id && !k.IsDeleted);

            if (kiralama == null)
                return NotFound();

            if (kiralama.KiralamaDurumu?.Ad != "Beklemede")
            {
                TempData["Mesaj"] = "Bu talep artık beklemede değil.";
                return RedirectToAction("Rentals");
            }

            var ehliyetBekleniyor = await _context.KiralamaDurumlari
                .FirstOrDefaultAsync(d => d.Ad == "Ehliyet Bekleniyor");

            if (ehliyetBekleniyor == null)
                return BadRequest("Ehliyet Bekleniyor durumu bulunamadı.");

            kiralama.KiralamaDurumuId = ehliyetBekleniyor.Id;

            await _context.SaveChangesAsync();

            TempData["Mesaj"] =
                "Talep kabul edildi. Kullanıcıdan ehliyet belgesi yüklemesi bekleniyor.";

            return RedirectToAction("Rentals");
        }

        // Kiralama talebini reddet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string redNedeni)
        {
            var kiralama = await _context.Kiralamalar
                .Include(k => k.KiralamaDurumu)
                .FirstOrDefaultAsync(k => k.Id == id && !k.IsDeleted);

            if (kiralama == null)
                return NotFound();

            if (kiralama.KiralamaDurumu?.Ad != "Beklemede")
            {
                TempData["Mesaj"] = "Bu talep artık beklemede değil.";
                return RedirectToAction("Rentals");
            }

            if (string.IsNullOrWhiteSpace(redNedeni))
            {
                TempData["Mesaj"] = "Reddetme nedeni yazmalısınız.";
                return RedirectToAction("Rentals");
            }

            var reddedildi = await _context.KiralamaDurumlari
                .FirstOrDefaultAsync(d => d.Ad == "Reddedildi");

            if (reddedildi == null)
                return BadRequest("Reddedildi durumu bulunamadı.");

            kiralama.RedNedeni = redNedeni.Trim();
            kiralama.KiralamaDurumuId = reddedildi.Id;

            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Kiralama talebi reddedildi.";

            return RedirectToAction("Rentals");
        }
        [HttpGet]
        public async Task<IActionResult> ViewLicense(int id)
        {
            var kiralama = await _context.Kiralamalar
                .FirstOrDefaultAsync(k => k.Id == id && !k.IsDeleted);

            if (kiralama == null)
                return NotFound();

            if (kiralama.KiralamaDurumuId !=
                (await _context.KiralamaDurumlari
                    .FirstAsync(d => d.Ad == "Ehliyet İncelemede")).Id)
                return BadRequest();

            if (string.IsNullOrEmpty(kiralama.EhliyetDosyaYolu))
                return NotFound();

            var uzanti = Path.GetExtension(kiralama.EhliyetDosyaYolu)
                .ToLowerInvariant();

            var klasor = Path.Combine(
                Directory.GetCurrentDirectory(),
                "PrivateUploads",
                "Ehliyetler");

            var dosyaYolu = Path.Combine(
                klasor,
                Path.GetFileName(kiralama.EhliyetDosyaYolu));

            if (!System.IO.File.Exists(dosyaYolu))
                return NotFound();

            var contentType = uzanti switch
            {
                ".pdf" => "application/pdf",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream"
            };

            return PhysicalFile(dosyaYolu, contentType);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveLicense(int id)
        {
            var kiralama = await _context.Kiralamalar
                .Include(k => k.KiralamaDurumu)
                .FirstOrDefaultAsync(k => k.Id == id && !k.IsDeleted);

            if (kiralama == null)
                return NotFound();

            if (kiralama.KiralamaDurumu?.Ad != "Ehliyet İncelemede")
            {
                TempData["Mesaj"] = "Bu kiralama ehliyet incelemesinde değil.";
                return RedirectToAction("Rentals");
            }

            if (string.IsNullOrEmpty(kiralama.EhliyetDosyaYolu))
            {
                TempData["Mesaj"] = "Ehliyet belgesi bulunamadı.";
                return RedirectToAction("Rentals");
            }

            var cakisma = await _context.Kiralamalar.AnyAsync(k =>
                k.Id != id &&
                k.AracId == kiralama.AracId &&
                k.KiralamaDurumu!.Ad == "Onaylandı" &&
                kiralama.BaslangicTarihi < k.BitisTarihi &&
                kiralama.BitisTarihi > k.BaslangicTarihi);

            if (cakisma)
            {
                TempData["Mesaj"] = "Bu araç aynı tarihlerde başka bir kullanıcıya kiralanmış.";
                return RedirectToAction("Rentals");
            }

            var onaylandi = await _context.KiralamaDurumlari
                .FirstOrDefaultAsync(d => d.Ad == "Onaylandı");

            if (onaylandi == null)
                return BadRequest("Onaylandı durumu bulunamadı.");

            kiralama.KiralamaDurumuId = onaylandi.Id;

            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Ehliyet kontrol edildi ve kiralama kesin olarak onaylandı.";

            return RedirectToAction("Rentals");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectLicense(int id, string redNedeni)
        {
            var kiralama = await _context.Kiralamalar
                .Include(k => k.KiralamaDurumu)
                .FirstOrDefaultAsync(k => k.Id == id && !k.IsDeleted);

            if (kiralama == null)
                return NotFound();

            if (kiralama.KiralamaDurumu?.Ad != "Ehliyet İncelemede")
            {
                TempData["Mesaj"] = "Bu kiralama ehliyet incelemesinde değil.";
                return RedirectToAction("Rentals");
            }

            if (string.IsNullOrWhiteSpace(redNedeni))
            {
                TempData["Mesaj"] = "Reddetme nedeni yazmalısınız.";
                return RedirectToAction("Rentals");
            }

            var reddedildi = await _context.KiralamaDurumlari
                .FirstOrDefaultAsync(d => d.Ad == "Reddedildi");

            if (reddedildi == null)
                return BadRequest("Reddedildi durumu bulunamadı.");

            kiralama.RedNedeni = redNedeni.Trim();
            kiralama.KiralamaDurumuId = reddedildi.Id;

            await _context.SaveChangesAsync();

            TempData["Mesaj"] = "Ehliyet reddedildi.";

            return RedirectToAction("Rentals");
        }
        [HttpGet]
        public async Task<IActionResult> ExcelRaporu()
        {
            var kiralamalar = await _context.Kiralamalar
            .Where(k => !k.IsDeleted)
            .Include(k => k.Kullanici)
            .Include(k => k.Arac)
            .Include(k => k.KiralamaDurumu)
            .ToListAsync();

            using var workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("Kiralama Raporu");

            string[] basliklar =
            {
        "Kiralama No",
        "Ad Soyad",
        "Marka",
        "Model",
        "Plaka",
        "Başlangıç Tarihi",
        "Bitiş Tarihi",
        "Toplam Ücret",
        "Durum",
        "Talep Tarihi"
    };

            for (int i = 0; i < basliklar.Length; i++)
            {
                worksheet.Cell(1, i + 1).Value = basliklar[i];
            }

            var satir = 2;

            foreach (var k in kiralamalar)
            {
                worksheet.Cell(satir, 1).Value = k.Id;
                worksheet.Cell(satir, 2).Value =
                    $"{k.Kullanici?.Ad} {k.Kullanici?.Soyad}";
                worksheet.Cell(satir, 3).Value = k.Arac?.Marka;
                worksheet.Cell(satir, 4).Value = k.Arac?.Model;
                worksheet.Cell(satir, 5).Value = k.Arac?.Plaka;
                worksheet.Cell(satir, 6).Value = k.BaslangicTarihi;
                worksheet.Cell(satir, 7).Value = k.BitisTarihi;
                worksheet.Cell(satir, 8).Value = (double)k.ToplamFiyat;
                worksheet.Cell(satir, 9).Value = k.KiralamaDurumu?.Ad;
                worksheet.Cell(satir, 10).Value = k.TalepTarihi;

                satir++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "KiralamaRaporu.xlsx");
        }
        [HttpGet]
        public async Task<IActionResult> PdfRaporu()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var kiralamalar = await _context.Kiralamalar
            .Where(k => !k.IsDeleted)
            .Include(k => k.Kullanici)
            .Include(k => k.Arac)
            .Include(k => k.KiralamaDurumu)
            .ToListAsync();

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header()
                        .Text("RENT A CAR - KİRALAMA RAPORU")
                        .FontSize(18)
                        .Bold()
                        .AlignCenter();

                    page.Content().PaddingVertical(15).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(30);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle).Text("No");
                            header.Cell().Element(HeaderStyle).Text("Müşteri");
                            header.Cell().Element(HeaderStyle).Text("Araç");
                            header.Cell().Element(HeaderStyle).Text("Plaka");
                            header.Cell().Element(HeaderStyle).Text("Tarih");
                            header.Cell().Element(HeaderStyle).Text("Ücret");

                            static IContainer HeaderStyle(IContainer cell)
                            {
                                return cell
                                    .Background(Colors.Grey.Lighten2)
                                    .Padding(5)
                                    .Border(1);
                            }
                        });

                        foreach (var k in kiralamalar)
                        {
                            table.Cell().Element(CellStyle).Text(k.Id.ToString());

                            table.Cell().Element(CellStyle)
                                .Text($"{k.Kullanici?.Ad} {k.Kullanici?.Soyad}");

                            table.Cell().Element(CellStyle)
                                .Text($"{k.Arac?.Marka} {k.Arac?.Model}");

                            table.Cell().Element(CellStyle)
                                .Text(k.Arac?.Plaka ?? "");

                            table.Cell().Element(CellStyle)
                                .Text($"{k.BaslangicTarihi:dd.MM.yyyy} - {k.BitisTarihi:dd.MM.yyyy}");

                            table.Cell().Element(CellStyle)
                                .Text($"{k.ToplamFiyat:N2} TL");
                        }

                        static IContainer CellStyle(IContainer cell)
                        {
                            return cell
                                .Border(1)
                                .BorderColor(Colors.Grey.Lighten2)
                                .Padding(5);
                        }
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text($"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}");
                });
            });

            var dosya = pdf.GeneratePdf();

            return File(dosya, "application/pdf", "KiralamaRaporu.pdf");
        }
    }
}