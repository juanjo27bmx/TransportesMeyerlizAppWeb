using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransportesMeyerlizAppWeb.Models
{
    public class Cliente
    {
        [Key]
        [Column("IDCliente")]
        public int IdCliente { get; set; }

        [ForeignKey(nameof(TipoDocumento))]
        [Column("IDTipoDocumento")]
        [Required(ErrorMessage = "Debe seleccionar un tipo de documento.")]
        public int IdTipoDocumento { get; set; }

        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [StringLength(15)]
        [RegularExpression(@"^\d{8,11}$", ErrorMessage = "El documento debe tener 8 dígitos (DNI) o 11 dígitos (RUC).")]
        public string NumeroDocumento { get; set; } = null!;

        [StringLength(150)]
        public string? RazonSocial { get; set; }

        [StringLength(100)]
        public string? Nombre { get; set; }

        [StringLength(100)]
        public string? Apellido { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [RegularExpression(@"^\d{9}$", ErrorMessage = "El teléfono debe tener 9 dígitos.")]
        public string Telefono { get; set; } = null!;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [StringLength(100)]
        public string Correo { get; set; } = null!;

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "La dirección debe tener al menos 5 caracteres.")]
        public string Direccion { get; set; } = null!;

        public bool Estado { get; set; } = true;

        public TipoDocumento? TipoDocumento { get; set; }
        public ICollection<ContratoAlquiler> ContratosAlquiler { get; set; } = new List<ContratoAlquiler>();
    }
}
