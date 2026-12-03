using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Entities;

public class Evidencia : RegistroSeguridad
{
    public string HashSha256 { get; set; } = string.Empty;
    public string RutaArchivo { get; set; } = string.Empty;
}