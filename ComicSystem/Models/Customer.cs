using System.ComponentModel.DataAnnotations;

namespace ComicSystem.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }

        [Required]
        [StringLength(255)]
        public string FullName { get; set; } = null!;

        [StringLength(15)]
        public string? PhoneNumber { get; set; }

        public DateTime RegistrationDate { get; set; }
    }
}
