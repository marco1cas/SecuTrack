using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Entities;

public class Activo : RegistroSeguridad
{
    public string TipoActivo { get; set; } = string.Empty;
    public string IpHost { get; set; } = string.Empty;
}