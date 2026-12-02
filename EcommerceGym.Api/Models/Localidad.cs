using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceGym.Api.Models
{
    public class Localidad
    {
        [Key] public int IdLocalidad { get; set; }
        //guarda el identificador oficial, que es lo que permite volver a sincronizar sin duplicar.
        [MaxLength(20)] public string CodigoGeoref { get; set; } = string.Empty;
        [MaxLength(150)] public string Nombre { get; set; } = string.Empty;
        //sirve para distinguir localidades con el mismo nombre dentro de una provincia.
        [MaxLength(150)] public string? Departamento { get; set; }

        public int IdProvincia { get; set; }
        [ForeignKey(nameof(IdProvincia))] public Provincia Provincia { get; set; } = null!;
    }
}
