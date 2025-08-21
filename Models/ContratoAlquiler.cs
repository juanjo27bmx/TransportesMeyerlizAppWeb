using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class ContratoAlquiler
    {
        [Key]
        [Column("IDContrato")]
        public int IdContrato { get; set; }

        [ForeignKey(nameof(Cliente))]
        [Column("IDCliente")]
        public int IdCliente { get; set; }

        [ForeignKey(nameof(Vehiculo))]
        [Column("IDVehiculo")]
        public int IdVehiculo { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [Required]
        public int KmInicial { get; set; }

        public int? KmFinal { get; set; }

        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal TarifaDiaria { get; set; }

        [NotMapped]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? MontoTotal { get; set; }  

        [ForeignKey(nameof(EstadoContrato))]
        [Column("IDEstadoContrato")]
        public int IdEstadoContrato { get; set; }

        [Column("IDContratoAnterior")]
        public int? IdContratoAnterior { get; set; }

        // RELACIONES
        public Cliente Cliente { get; set; } = null!;
        public Vehiculo Vehiculo { get; set; } = null!;
        public EstadoContrato EstadoContrato { get; set; } = null!;
        public ContratoAlquiler? ContratoAnterior { get; set; }
        public ICollection<ContratoAlquiler> ContratosRenovados { get; set; } = new List<ContratoAlquiler>();
        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    }
}
