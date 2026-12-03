using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Entities;

public class AccionContencion : RegistroSeguridad
{
    public string Medida { get; set; } = string.Empty;
}