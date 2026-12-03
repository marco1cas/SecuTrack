using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Entities;

public class CuentaComprometida : RegistroSeguridad
{
    public string CuentaAfectada { get; set; } = string.Empty;
}