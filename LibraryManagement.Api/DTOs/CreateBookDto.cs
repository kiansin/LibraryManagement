using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Api.DTOs
{
    public class CreateBookDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string ISBN { get; set; } = string.Empty;

        [Range(1000, 2100)]
        public int PublishedYear { get; set; }
        public bool IsAvailable { get; set; }
    }
}
