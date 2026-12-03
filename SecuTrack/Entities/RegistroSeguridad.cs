using SecuTrack.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Entities
{

    public abstract class RegistroSeguridad : IEntidad
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public Severidad Severidad { get; set; } = Severidad.Baja;
        public EstadoRegistro Estado { get; set; } = EstadoRegistro.Abierto;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public string RegistradoPor { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
    }

}
