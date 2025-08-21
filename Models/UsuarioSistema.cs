using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class UsuarioSistema
    {
        [Key]
        [Column("IDUsuario")]
        public int IdUsuario { get; set; }

        [Required, StringLength(50)]
        public string Usuario { get; set; } = null!;

        [Required, StringLength(255)]
        public string ClaveHash { get; set; } = null!;

        [ForeignKey(nameof(Rol))]
        [Column("IDRol")]
        public int IdRol { get; set; }

        public bool Estado { get; set; }

        [Required]
        public int IntentosFallidos { get; set; }

        public DateTime? FechaUltimoIntento { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; }

        public RolSistema Rol { get; set; } = null!;
    }
}
