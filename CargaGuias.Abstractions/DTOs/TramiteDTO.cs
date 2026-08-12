using System;
using System.Collections.Generic;
using System.Text;

namespace CargaGuias.Abstractions.DTOs
{
    public class TramiteDTO
    {
        public int IdTramite { get; set; }

        public string NumeroCartaPorte { get; set; } = null!;

        public string NumeroTramiteDgr { get; set; } = null!;

        public DateTime FechaFinalizacion { get; set; }

        public int AnioFiscal { get; set; }
    }
}
