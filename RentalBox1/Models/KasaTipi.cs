namespace RentalBox1.Models
{
    public class KasaTipi
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";

        public List<AracBilgileri> Araclar { get; set; } = new();

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}