using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceGym.Shared.DTOs
{
    public class LocalidadDto
    {
        public int IdLocalidad { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Departamento { get; set; }
    }
}
