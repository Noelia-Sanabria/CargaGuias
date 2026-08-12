using System;
using System.Collections.Generic;

namespace CargaGuias.Data.Models;

public partial class Configuracion
{
    public int IdConfiguracion { get; set; }

    public string UsuarioDgr { get; set; } = null!;

    public string ContrasenaDgr { get; set; } = null!;
}
