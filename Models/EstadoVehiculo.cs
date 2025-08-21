using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class EstadoVehiculo
    {
        [Key]
        [Column("IDEstadoVehiculo")]
        public int IdEstadoVehiculo { get; set; }

        [Required, StringLength(20)]
        public string Nombre { get; set; } = null!;

        [StringLength(100)]
        public string? Descripcion { get; set; }

        public ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
    }
}

