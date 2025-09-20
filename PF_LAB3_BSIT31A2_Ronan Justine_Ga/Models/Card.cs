using System.ComponentModel.DataAnnotations;

namespace PF_LAB3_BSIT31A2_Ronan_Justine_Ga.Models
{
    public class Card
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Card name is required")]
        [StringLength(100, ErrorMessage = "Card name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Rarity is required")]
        public string Rarity { get; set; } = string.Empty;

        [Required(ErrorMessage = "Character name is required")]
        [StringLength(50, ErrorMessage = "Character name cannot exceed 50 characters")]
        public string Character { get; set; } = string.Empty;

        [Url(ErrorMessage = "Please enter a valid URL")]
        public string? ImageUrl { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Range(1, 999, ErrorMessage = "Card number must be between 1 and 999")]
        public int CardNumber { get; set; }

        [Required(ErrorMessage = "Type is required")]
        public string Type { get; set; } = string.Empty; // Spell, Item, etc.

        [StringLength(200, ErrorMessage = "Effect cannot exceed 200 characters")]
        public string? Effect { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.Now;

        // Navigation property for user who created the card
        public string? UserId { get; set; }
    }
}