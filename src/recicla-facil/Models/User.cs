using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace recicla_facil.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required][EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required][MaxLength(20)] 
        public string Document { get; set; } = string.Empty;

        [Required][MaxLength(10)]
        public string DocumentType { get; set; } = string.Empty;

        [Required]
        public string UserType { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? Phone { get; set; }
        [Required]
        public int AddressId { get; set; } 
        [ForeignKey("AddressId")]
        public Address Address { get; set; } = null!;

        public int Points { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
