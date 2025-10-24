using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace recicla_facil.Models
{
    public class GarbageCollectionFeedback
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int GarbageCollectionId { get; set; }

        [ForeignKey("GarbageCollectionId")]
        public GarbageCollection GarbageCollection { get; set; }

      
        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [Required]
        public string Comment { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }
    }
}
