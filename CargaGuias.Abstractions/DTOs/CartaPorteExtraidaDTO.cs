using System;
using System.Collections.Generic;
using System.Text;

namespace CargaGuias.Abstractions.DTOs
{
    public class CartaPorteExtraidaDTO
    {
        public string NumeroCpe { get; set; } = null!;
        public DateTime Fecha { get; set; }

        public string CuitProductor { get; set; } = null!;
        public string RazonSocialProductor { get; set; } = null!;

        public string TipoOperacion { get; set; } = null!;

        public string CategoriaProducto { get; set; } = null!;
        public string Producto { get; set; } = null!;

        public decimal PesoBruto { get; set; }
        public decimal PesoTara { get; set; }
        public decimal PesoNeto { get; set; }

        public string LocalidadOrigen { get; set; } = null!;
        public string ProvinciaOrigen { get; set; } = null!;

        public string LocalidadDestino { get; set; } = null!;
        public string ProvinciaDestino { get; set; } = null!;
        public string DireccionDestino { get; set; } = null!;
        public string? NumeroPlanta { get; set; }

        public string CuitDestinatario { get; set; } = null!;
        public string RazonSocialDestinatario { get; set; } = null!;

        public string CuitTransportista { get; set; } = null!;
        public string RazonSocialTransportista { get; set; } = null!;
        public string DominioVehiculo { get; set; } = null!;
        public string DominioAcoplado { get; set; } = null!;
    }
}
