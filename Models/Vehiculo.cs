using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class Vehiculo
    {
        [Key]
        [Column("IDVehiculo")]
        public int IdVehiculo { get; set; }

        [Required, StringLength(10)]
        public string Placa { get; set; } = null!;

        [ForeignKey(nameof(Modelo))]
        [Column("IDModelo")]
        public int IdModelo { get; set; }

        [Column("Año")]
        public int Anio { get; set; }

        [StringLength(35)]
        public string? Color { get; set; }

        [StringLength(30)]
        public string? Tipo { get; set; }

        [Required]
        public int KmActual { get; set; }

        [ForeignKey(nameof(EstadoVehiculo))]
        [Column("IDEstadoVehiculo")]
        public int IdEstadoVehiculo { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; }

        // Relaciones
        public Modelo? Modelo { get; set; }
        public EstadoVehiculo? EstadoVehiculo { get; set; }
        public ICollection<ContratoAlquiler> ContratosAlquiler { get; set; } = new List<ContratoAlquiler>();
        public ICollection<Mantenimiento> Mantenimientos { get; set; } = new List<Mantenimiento>();

        // Propiedad auxiliar para seleccionar la Marca en la vista
        [NotMapped]
        [Required(ErrorMessage = "Debe seleccionar una marca.")]
        public int IdMarca { get; set; }
    }
}
