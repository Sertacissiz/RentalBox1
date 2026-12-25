namespace RentalBox1.Models
{
    public class KiralamaDurumu
    {
        public int Id { get; set; }

        public string Ad { get; set; } = "";

        public List<Kiralama> Kiralamalar { get; set; } = new();

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}