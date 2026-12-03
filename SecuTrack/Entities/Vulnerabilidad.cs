using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Entities;

public class Vulnerabilidad : RegistroSeguridad
{
    public string CodigoCve { get; set; } = string.Empty;
}