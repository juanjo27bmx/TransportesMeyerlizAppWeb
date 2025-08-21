using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class MetodoPago
    {
        [Key]
        [Column("IDMetodoPago")]
        public int IdMetodoPago { get; set; }

        [Required, StringLength(50)]
        public string Nombre { get; set; } = null!;

        [StringLength(150)]
        public string? Descripcion { get; set; }

        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    }
}
