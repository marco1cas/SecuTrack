using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Entities;

public class Alerta : RegistroSeguridad
{
    public string Fuente { get; set; } = string.Empty;
}