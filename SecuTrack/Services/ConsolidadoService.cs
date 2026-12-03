using System;
using System.Collections.Generic;
using System.Text;
using SecuTrack.Entities;

namespace SecuTrack.Services;

public class ConsolidadoService
{
    private readonly List<Func<IEnumerable<RegistroSeguridad>>> _fuentes = new();

    public void RegistrarFuente<T>(IRegistroService<T> servicio) where T : RegistroSeguridad
    {
        _fuentes.Add(() => servicio.ObtenerTodos());
    }

    public List<RegistroSeguridad> ObtenerConsolidado()
    {
        return _fuentes
            .SelectMany(f => f())
            .OrderByDescending(r => r.FechaRegistro)
            .ToList();
    }
}