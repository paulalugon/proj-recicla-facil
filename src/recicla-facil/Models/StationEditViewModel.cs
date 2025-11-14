using System.ComponentModel.DataAnnotations;

namespace recicla_facil.Models
{
    public class StationEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [Display(Name = "Nome do Ponto")]
        public string Name { get; set; }

        [Display(Name = "Telefone")]
        public string? Phone { get; set; }

        [Display(Name = "Instruções Especiais")]
        public string? Instructions { get; set; }

        public Address Address { get; set; }

        public List<Material> AllMaterials { get; set; } = new List<Material>();

        public Dictionary<int, decimal> MaterialPoints { get; set; } = new Dictionary<int, decimal>();
    }
}