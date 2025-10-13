using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace recicla_facil.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required][EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required][MaxLength(14)]
        public string Document { get; set; }
        [Required][MaxLength(10)]
        public string DocumentType { get; set; }
        [Required]
        public string UserType { get; set; }
        [MaxLength(30)]
        public string? Phone { get; set; }
        [Required]
        public int AddressId { get; set; }
        [ForeignKey("AddressId")]
        public Address Address { get; set; }
        public int Points { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
