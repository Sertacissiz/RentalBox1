using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using RentalBox1.Models;
using RentalBox1.Data;
using System.Diagnostics;

namespace RentalBox1.Controllers
{
    public class HomeController : Controller
    {
        private readonly UygulamaDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            UygulamaDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                ToplamArac = await _context.Araclar.CountAsync(),

                ToplamKiralama = await _context.Kiralamalar.CountAsync(),

                BekleyenKiralama = await _context.Kiralamalar
                    .CountAsync(k => k.KiralamaDurumu != null &&
                                     k.KiralamaDurumu.Ad == "Beklemede"),

                OnaylananKiralama = await _context.Kiralamalar
                    .CountAsync(k => k.KiralamaDurumu != null &&
                                     k.KiralamaDurumu.Ad == "Onaylandı"),

                ToplamKullanici = await _userManager.Users.CountAsync(),

                SonKiralamalar = await _context.Kiralamalar
                    .Include(k => k.Kullanici)
                    .Include(k => k.Arac)
                    .Include(k => k.KiralamaDurumu)
                    .OrderByDescending(k => k.TalepTarihi)
                    .Take(5)
                    .ToListAsync()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Hakkimizda()
        {
            return View();
        }

        public IActionResult Filo()
        {
            return View();
        }

        public IActionResult Iletişim()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}