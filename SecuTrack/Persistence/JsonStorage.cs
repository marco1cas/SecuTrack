using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Persistence;

public interface IJsonStorage
{
    List<T> Cargar<T>(string nombreArchivo);
    void Guardar<T>(string nombreArchivo, List<T> datos);
}