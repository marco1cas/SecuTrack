
using System;
using System.Collections.Generic;
using System.Text;
using SecuTrack.Entities;
using SecuTrack.Repositories;

namespace SecuTrack.Services;

public class RegistroService<T> : IRegistroService<T> where T : RegistroSeguridad
{
    private readonly IRepositorio<T> _repo;

    public RegistroService(IRepositorio<T> repo) => _repo = repo;

    public void Registrar(T entidad)
    {
        if (string.IsNullOrWhiteSpace(entidad.Titulo))
            throw new ArgumentException("El título es obligatorio.");

        entidad.FechaRegistro = DateTime.Now;
        _repo.Agregar(entidad);
    }
    public void Actualizar(T entidad)
    {
        if (string.IsNullOrWhiteSpace(entidad.Titulo))
            throw new ArgumentException("El título es obligatorio.");
        _repo.Actualizar(entidad);

    }
    public void Eliminar(int id) => _repo.Eliminar(id);
    public T? ObtenerPorId(int id) => _repo.ObtenerPorId(id); 
    public List<T> ObtenerTodos() => _repo.ObtenerTodos();
}