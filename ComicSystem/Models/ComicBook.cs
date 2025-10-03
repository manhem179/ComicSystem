using System.ComponentModel.DataAnnotations;

namespace ComicSystem.Models
{
    public class ComicBook
    {
        public int ComicBookID { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; } = null!;

        [StringLength(255)]
        public string? Author { get; set; }

        [Range(0, 1000000)]
        public decimal PricePerDay { get; set; }
    }
}
