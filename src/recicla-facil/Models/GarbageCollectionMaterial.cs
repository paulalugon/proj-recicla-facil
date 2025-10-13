using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace recicla_facil.Models
{
    public class GarbageCollectionMaterial
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int GarbageCollectionId { get; set; }
        [ForeignKey("GarbageCollectionId")]
        public GarbageCollection GarbageCollection { get; set; }
        [Required]
        public int MaterialId { get; set; }
        [ForeignKey("MaterialId")]
        public Material Material { get; set; }
        [Required]
        public decimal WeightKg { get; set; }
        public int Points { get; set; } = 0;
    }
}
