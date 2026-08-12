using System;
using System.Collections.Generic;

namespace CargaGuias.Data.Models;

public partial class Destinatario
{
    public int IdDestinatario { get; set; }

    public string Nombre { get; set; } = null!;

    public string NumeroWhatsapp { get; set; } = null!;

    public bool Activo { get; set; }
}
