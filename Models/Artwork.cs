using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtGalleryMVC.Models
{
    public class Artwork
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Artist Name")]
        public string ArtistName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Medium { get; set; } = string.Empty;

        [Range(1, 1000000)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "AVAILABLE";

        public string? ImagePath { get; set; }

        [NotMapped]
        [Display(Name = "Artwork Image")]
        public IFormFile? ImageFile { get; set; }
    }
}
