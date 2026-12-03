using SecuTrack.Entities;
using SecuTrack.Persistence;

namespace SecuTrack.Repositories;

public class RegistroRepository<T> : IRepositorio<T>
    where T : RegistroSeguridad
{
    private readonly IJsonStorage _storage;
    private readonly string _archivo;
    private readonly List<T> _datos;

    public RegistroRepository(IJsonStorage storage)
    {
        _storage = storage;
        _archivo = $"{typeof(T).Name}.json";
        _datos = _storage.Cargar<T>(_archivo);
    }

    public List<T> ObtenerTodos() => _datos.ToList();

    public T? ObtenerPorId(int id) => _datos.FirstOrDefault(x => x.Id == id);

    public void Agregar(T entidad)
    {
        entidad.Id = _datos.Any() ? _datos.Max(x => x.Id) + 1 : 1;
        _datos.Add(entidad);
        _storage.Guardar(_archivo, _datos);
    }

    public void Actualizar(T entidad)
    {
        var idx = _datos.FindIndex(x => x.Id == entidad.Id);
        if (idx >= 0)
        {
            _datos[idx] = entidad;
            _storage.Guardar(_archivo, _datos);
        }
    }

    public void Eliminar(int id)
    {
        _datos.RemoveAll(x => x.Id == id);
        _storage.Guardar(_archivo, _datos);
    }
}
    internal class RegistroRepository
    {
   }

