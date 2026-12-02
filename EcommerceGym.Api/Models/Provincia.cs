using System.ComponentModel.DataAnnotations;

namespace EcommerceGym.Api.Models
{
    public class Provincia
    {
        [Key] public int IdProvincia { get; set; }
        //guarda el identificador oficial, que es lo que permite volver a sincronizar sin duplicar.
        [MaxLength(10)] public string CodigoGeoref { get; set; } = string.Empty;
        [MaxLength(100)] public string Nombre { get; set; } = string.Empty;

        public List<Localidad> Localidades { get; set; } = new();
    }
}
