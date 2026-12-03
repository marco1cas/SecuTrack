using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Entities;

public class Ioc : RegistroSeguridad
{
    public string TipoIoc { get; set; } = string.Empty;
    public string Valor { get; set; } = string.Empty;
}