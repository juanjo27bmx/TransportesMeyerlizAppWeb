using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class EstadoContrato
    {
        [Key]
        [Column("IDEstadoContrato")]
        public int IdEstadoContrato { get; set; }

        [Required, StringLength(20)]
        public string Nombre { get; set; } = null!;

        [StringLength(100)]
        public string? Descripcion { get; set; }

        public ICollection<ContratoAlquiler> ContratosAlquiler { get; set; } = new List<ContratoAlquiler>();
    }
}
