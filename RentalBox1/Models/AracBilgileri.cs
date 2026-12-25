namespace RentalBox1.Models
{
    public class AracBilgileri
    {
        public int Id { get; set; }

        public string Marka { get; set; } = "";
        public string Model { get; set; } = "";

        public int ModelYili { get; set; }
        public string Plaka { get; set; } = "";

        public decimal GunlukFiyat { get; set; }

        public bool MusaitMi { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }

        // Yakıt türü
        public int? YakitTuruId { get; set; }
        public YakitTuru? YakitTuru { get; set; }

        // Vites türü
        public int? VitesTuruId { get; set; }
        public VitesTuru? VitesTuru { get; set; }

        // Kasa tipi
        public int? KasaTipiId { get; set; }
        public KasaTipi? KasaTipi { get; set; }
        public List<Kiralama> Kiralamalar { get; set; } = new();
    }
}