using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class TipoMantenimiento
    {
        [Key]
        [Column("IDTipoMantenimiento")]
        public int IdTipoMantenimiento { get; set; }

        [Required, StringLength(50)]
        public string Nombre { get; set; } = null!;

        [StringLength(100)]
        public string? Descripcion { get; set; }

        public ICollection<Mantenimiento> Mantenimientos { get; set; } = new List<Mantenimiento>();
    }
}
