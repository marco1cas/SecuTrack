using System;
using System.Collections.Generic;
using System.Text;
namespace SecuTrack.Repositories;

public interface ILecturaRepo<T>
{
    List<T> ObtenerTodos();
    T? ObtenerPorId(int id);
}