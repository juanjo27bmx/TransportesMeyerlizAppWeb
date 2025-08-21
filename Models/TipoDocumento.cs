using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class TipoDocumento
    {
        [Key]
        [Column("IDTipoDocumento")]
        public int IdTipoDocumento { get; set; }

        [Required, StringLength(3)]
        public string Codigo { get; set; } = null!;

        [StringLength(50)]
        public string? Descripcion { get; set; }

        public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
    }
}
