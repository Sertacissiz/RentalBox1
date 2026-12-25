using Microsoft.AspNetCore.Identity;

namespace RentalBox1.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}
