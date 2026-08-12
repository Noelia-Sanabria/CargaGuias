using System;
using System.Collections.Generic;

namespace CargaGuias.Data.Models;

public partial class Tramite
{
    public int IdTramite { get; set; }

    public int IdUsuario { get; set; }

    public string NumeroCartaPorte { get; set; } = null!;

    public string NumeroTramiteDgr { get; set; } = null!;

    public DateTime FechaFinalizacion { get; set; }

    public int AnioFiscal { get; set; }

    public virtual ICollection<Documento> Documentos { get; set; } = new List<Documento>();

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
