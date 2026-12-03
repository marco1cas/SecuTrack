using System;
using System.Collections.Generic;
using System.Text;
namespace SecuTrack.Entities;

public class Incidente : RegistroSeguridad
{
    public string TipoIncidente { get; set; } = string.Empty;
    public string ActivoAfectado { get; set; } = string.Empty;
}