using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Repositories;

public interface IRepositorio<T> : ILecturaRepo<T>, IEscrituraRepo<T>
{
}