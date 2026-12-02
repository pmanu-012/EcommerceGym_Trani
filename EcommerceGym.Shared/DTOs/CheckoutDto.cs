using System.ComponentModel.DataAnnotations;
namespace EcommerceGym.Shared.DTOs;

public class CheckoutDto
{
    [Required(ErrorMessage = "La calle es obligatoria.")]
    [StringLength(150)]
    public string Calle { get; set; } = string.Empty;

    [Required(ErrorMessage = "El número es obligatorio.")]
    [StringLength(20)]
    public string Numero { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná la provincia y la localidad.")]
    public int IdLocalidad { get; set; }

    [Required(ErrorMessage = "El código postal es obligatorio.")]
    [RegularExpression(@"^[A-Za-z]?\d{4}([A-Za-z]{3})?$",
        ErrorMessage = "Ingresá un código postal válido (por ejemplo 6300, L6300 o L6300AAA).")] // valida el formato
    public string CodigoPostal { get; set; } = string.Empty;
}