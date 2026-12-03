using System;
using System.Collections.Generic;
using System.Text;

using SecuTrack.Entities;

namespace SecuTrack.Services;

public class AppServices
{
    public required IRegistroService<Incidente> Incidentes { get; init; }
    public required IRegistroService<Alerta> Alertas { get; init; }
    public required IRegistroService<Activo> Activos { get; init; }
    public required IRegistroService<Ioc> Iocs { get; init; }
    public required IRegistroService<Evidencia> Evidencias { get; init; }
    public required IRegistroService<AccionContencion> Contenciones { get; init; }
    public required IRegistroService<Vulnerabilidad> Vulnerabilidades { get; init; }
    public required IRegistroService<CuentaComprometida> Cuentas { get; init; }
    public required IRegistroService<Escalamiento> Escalamientos { get; init; }
    public required IRegistroService<LeccionCierre> Lecciones { get; init; }
    public required ConsolidadoService Consolidado { get; init; }
}