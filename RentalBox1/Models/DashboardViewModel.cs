using RentalBox1.Models;

namespace RentalBox1.Models
{
    public class DashboardViewModel
    {
        public int ToplamArac { get; set; }

        public int ToplamKiralama { get; set; }

        public int BekleyenKiralama { get; set; }

        public int OnaylananKiralama { get; set; }

        public int ToplamKullanici { get; set; }

        public List<Kiralama> SonKiralamalar { get; set; } = new();
    }
}