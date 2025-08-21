using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class Mantenimiento
    {
        [Key]
        [Column("IDMantenimiento")]
        public int IdMantenimiento { get; set; }

        [ForeignKey(nameof(Vehiculo))]
        [Column("IDVehiculo")]
        public int IdVehiculo { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [ForeignKey(nameof(TipoMantenimiento))]
        [Column("IDTipoMantenimiento")]
        public int IdTipoMantenimiento { get; set; }

        [StringLength(255)]
        public string? Observaciones { get; set; }

        [Required]
        public int Kilometraje { get; set; }

        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal Costo { get; set; }

        public Vehiculo Vehiculo { get; set; } = null!;
        public TipoMantenimiento TipoMantenimiento { get; set; } = null!;
    }
}
