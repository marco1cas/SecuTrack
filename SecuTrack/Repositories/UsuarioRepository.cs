using SecuTrack.Entities;
using SecuTrack.Enums;
using SecuTrack.Persistence;
using SecuTrack.Security;

namespace SecuTrack.Repositories;

public class UsuarioRepository : IRepositorio<Usuario>
{
    private const string Archivo = "Usuarios.json";
    private readonly IJsonStorage _storage;
    private readonly List<Usuario> _datos;

    public UsuarioRepository(IJsonStorage storage, IHashService hashService)
    {
        _storage = storage;
        _datos = _storage.Cargar<Usuario>(Archivo);

        // Precarga SOLO si está vacío (evita duplicados)
        if (!_datos.Any())
        {
            _datos.Add(new Usuario
            {
                Id = 1,
                Nombre = "Administrador",
                Username = "admin",
                Correo = "admin@secutrack.com",
                PasswordHash = hashService.Hash("Admin123!"),
                Rol = RolUsuario.Administrador,
                Activo = true
            });
            _datos.Add(new Usuario
            {
                Id = 2,
                Nombre = "Analista Uno",
                Username = "analista",
                Correo = "analista@secutrack.com",
                PasswordHash = hashService.Hash("Analista123!"),
                Rol = RolUsuario.Analista,
                Activo = true
            });
            _storage.Guardar(Archivo, _datos);
        }
    }

    public List<Usuario> ObtenerTodos() => _datos.ToList();
    public Usuario? ObtenerPorId(int id) => _datos.FirstOrDefault(u => u.Id == id);
    public Usuario? ObtenerPorUsername(string username) =>
        _datos.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

    public void Agregar(Usuario entidad)
    {
        entidad.Id = _datos.Any() ? _datos.Max(x => x.Id) + 1 : 1;
        _datos.Add(entidad);
        _storage.Guardar(Archivo, _datos);
    }

    public void Actualizar(Usuario entidad)
    {
        var idx = _datos.FindIndex(x => x.Id == entidad.Id);
        if (idx >= 0)
        {
            _datos[idx] = entidad;
            _storage.Guardar(Archivo, _datos);
        }
    }

    public void Eliminar(int id)
    {
        _datos.RemoveAll(x => x.Id == id);
        _storage.Guardar(Archivo, _datos);
    }
}