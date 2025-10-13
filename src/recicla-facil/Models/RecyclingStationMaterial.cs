using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace recicla_facil.Models
{
    public class RecyclingStationMaterial
    {
        [Required]
        public int RecyclingStationId { get; set; }
        [ForeignKey("RecyclingStationId")]
        public RecyclingStation RecyclingStation { get; set; }
        [Required]
        public int MaterialId { get; set; }
        [ForeignKey("MaterialId")]
        public Material Material { get; set; }
        [Required]
        public decimal PointsPerKg { get; set; } = 1.0m;
    }
}
