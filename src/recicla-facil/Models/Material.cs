using System.ComponentModel.DataAnnotations;
namespace recicla_facil.Models
{
    public class Material
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
    }
}
