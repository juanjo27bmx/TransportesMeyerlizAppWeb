using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class Pago
    {
        [Key]
        [Column("IDPago")]
        public int IdPago { get; set; }

        [ForeignKey(nameof(ContratoAlquiler))]
        [Column("IDContrato")]
        public int IdContrato { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime FechaPago { get; set; } = DateTime.Now;

        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal Monto { get; set; }

        [ForeignKey(nameof(MetodoPago))]
        [Column("IDMetodoPago")]
        public int IdMetodoPago { get; set; }

        [StringLength(200)]
        public string? Detalle { get; set; }

        // =============================
        // RELACIONES
        // =============================
        public ContratoAlquiler ContratoAlquiler { get; set; } = null!;
        public MetodoPago MetodoPago { get; set; } = null!;
    }
}
