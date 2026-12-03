using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Entities;

public class LeccionCierre : RegistroSeguridad
{
    public string CausaRaiz { get; set; } = string.Empty;
}