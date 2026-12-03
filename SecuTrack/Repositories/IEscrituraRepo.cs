using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Repositories;

public interface IEscrituraRepo<T>
{
    void Agregar(T entidad);
    void Actualizar(T entidad);
    void Eliminar(int id);
}