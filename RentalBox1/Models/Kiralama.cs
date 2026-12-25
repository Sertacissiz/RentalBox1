using System.ComponentModel.DataAnnotations;

namespace RentalBox1.Models
{
    public class Kiralama
    {
        public int Id { get; set; }

        public string KullaniciId { get; set; } = "";
        public ApplicationUser? Kullanici { get; set; }

        public int AracId { get; set; }
        public AracBilgileri? Arac { get; set; }

        [DataType(DataType.Date)]
        public DateTime BaslangicTarihi { get; set; }

        [DataType(DataType.Date)]
        public DateTime BitisTarihi { get; set; }

        public decimal ToplamFiyat { get; set; }

        public int KiralamaDurumuId { get; set; }
        public KiralamaDurumu? KiralamaDurumu { get; set; }

        public DateTime TalepTarihi { get; set; } = DateTime.Now;

        public string? EhliyetDosyaYolu { get; set; }

        public string? RedNedeni { get; set; }
        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }
    }
}