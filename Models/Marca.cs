using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class Marca
    {
        [Key]
        public int IdMarca { get; set; }

        [Required, StringLength(50)]
        public string Nombre { get; set; } = null!;

        public ICollection<Modelo> Modelos { get; set; } = new List<Modelo>();
    }
}
