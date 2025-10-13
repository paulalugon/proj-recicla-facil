using System.ComponentModel.DataAnnotations;
namespace recicla_facil.Models
{
    public class Address
    {
        [Key]
        public int Id { get; set; }
        [Required][MaxLength(150)]
        public string Street { get; set; }
        [Required][MaxLength(10)]
        public string Number { get; set; }
        [Required][MaxLength(50)]
        public string Neighborhood { get; set; }
        [MaxLength(50)]
        public string? Complement { get; set; }
        [Required][MaxLength(2)]
        public string State { get; set; }
        [Required][MaxLength(100)]
        public string City { get; set; }
        [Required][MaxLength(10)]
        public string PostalCode { get; set; }
        [Required]
        public decimal Latitude { get; set; }
        [Required]
        public decimal Longitude { get; set; }
    }
}
