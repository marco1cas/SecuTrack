using SecuTrack.Entities;
using SecuTrack.Forms;
using SecuTrack.Persistence;
using SecuTrack.Repositories;
using SecuTrack.Security;
using SecuTrack.Services;

namespace SecuTrack;

static class Program
{
    private static RegistroService<T> Crear<T>(IJsonStorage s, ConsolidadoService c)
        where T : RegistroSeguridad
    {
        var srv = new RegistroService<T>(new RegistroRepository<T>(s));
        c.RegistrarFuente(srv);
        return srv;
    }

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        IJsonStorage storage = new JsonStorage();
        IHashService hash = new Sha256HashService();
        var auth = new AuthService(new UsuarioRepository(storage, hash), hash);
        var c = new ConsolidadoService();

        var servicios = new AppServices
        {
            Incidentes = Crear<Incidente>(storage, c),
            Alertas = Crear<Alerta>(storage, c),
            Activos = Crear<Activo>(storage, c),
            Iocs = Crear<Ioc>(storage, c),
            Evidencias = Crear<Evidencia>(storage, c),
            Contenciones = Crear<AccionContencion>(storage, c),
            Vulnerabilidades = Crear<Vulnerabilidad>(storage, c),
            Cuentas = Crear<CuentaComprometida>(storage, c),
            Escalamientos = Crear<Escalamiento>(storage, c),
            Lecciones = Crear<LeccionCierre>(storage, c),
            Consolidado = c
        };

        using (var login = new FormLogin(auth))
        {
            if (login.ShowDialog() != DialogResult.OK) return;
        }

        Application.Run(new FormPrincipal(servicios));
    }
}