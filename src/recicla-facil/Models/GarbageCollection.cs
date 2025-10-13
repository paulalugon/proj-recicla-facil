using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace recicla_facil.Models
{
    public class GarbageCollection
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int RecyclingStationId { get; set; }
        [ForeignKey("RecyclingStationId")]
        public RecyclingStation RecyclingStation { get; set; }
        [Required]
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        [Required]
        public DateTime Date { get; set; }
        public string? Note { get; set; }
        public int Points { get; set; } = 0;
        [Required]
        public string Status { get; set; } = "PENDING";
        public int? ConfirmationStaffId { get; set; }
        [ForeignKey("ConfirmationStaffId")]
        public User? ConfirmationStaff { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public string? ConfirmationNote { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<GarbageCollectionMaterial>? Materials { get; set; }
    }
}
