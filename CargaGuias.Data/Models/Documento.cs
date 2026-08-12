using System;
using System.Collections.Generic;

namespace CargaGuias.Data.Models;

public partial class Documento
{
    public int IdDocumento { get; set; }

    public int IdTramite { get; set; }

    public string TipoDocumento { get; set; } = null!;

    public string NombreArchivo { get; set; } = null!;

    public string UbicacionArchivo { get; set; } = null!;

    public virtual Tramite IdTramiteNavigation { get; set; } = null!;
}
