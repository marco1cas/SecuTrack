using System;
using System.Collections.Generic;
using System.Text;

using SecuTrack.Entities;

namespace SecuTrack.Services;

public interface IRegistroService<T> where T : RegistroSeguridad
{
    void Registrar(T entidad);
    void Actualizar(T entidad);
    void Eliminar(int entidad);
    T? ObtenerPorId(int id);
    List<T> ObtenerTodos();
}