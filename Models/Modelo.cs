using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class Modelo
    {
        [Key]
        [Column("IDModelo")]
        public int IdModelo { get; set; }

        [Required, StringLength(50)]
        public string Nombre { get; set; } = null!;

        [ForeignKey(nameof(Marca))]
        [Column("IDMarca")]
        public int IdMarca { get; set; }

        public Marca Marca { get; set; } = null!;
        public ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
    }
}
