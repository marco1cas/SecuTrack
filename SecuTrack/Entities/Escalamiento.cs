using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Entities;

public class Escalamiento : RegistroSeguridad
{
    public string Destino { get; set; } = string.Empty;
}