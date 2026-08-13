using System.ComponentModel.DataAnnotations;

namespace examenIIppi.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La marca del vehículo es obligatoria.")]
        [StringLength(30, ErrorMessage = "La marca no puede exceder 30 caracteres.")]
        [Display(Name = "Marca")]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "El modelo del vehículo es obligatorio.")]
        [StringLength(30, ErrorMessage = "El modelo no puede exceder 30 caracteres.")]
        [Display(Name = "Modelo")]
        public string Modelo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El año de fabricación es obligatorio.")]
        [Range(1990, 2027, ErrorMessage = "Ingrese un año válido entre 1990 y 2027.")]
        [Display(Name = "Año")]
        public int Anio { get; set; }

        [Required(ErrorMessage = "El precio de venta es obligatorio.")]
        [Range(0.01, 10000000.00, ErrorMessage = "El precio debe ser un valor positivo.")]
        [DataType(DataType.Currency)]
        [Display(Name = "Precio (L)")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un tipo de vehículo.")]
        [Display(Name = "Categoría / Tipo")]
        public string TipoVehiculo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La URL de la fotografía es obligatoria.")]
        [Url(ErrorMessage = "Ingrese una URL de imagen válida.")]
        [Display(Name = "URL Fotografía")]
        public string FotografiaUrl { get; set; } = string.Empty;

        [Display(Name = "Disponible para Venta")]
        public bool Disponible { get; set; }
    }
}