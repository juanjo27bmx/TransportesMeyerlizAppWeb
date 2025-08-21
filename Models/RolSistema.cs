using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class RolSistema
    {
        [Key]
        [Column("IDRol")]
        public int IdRol { get; set; }

        [Required, StringLength(30)]
        public string Nombre { get; set; } = null!;

        [StringLength(100)]
        public string? Descripcion { get; set; }

        public ICollection<UsuarioSistema> Usuarios { get; set; } = new List<UsuarioSistema>();
    }
}
