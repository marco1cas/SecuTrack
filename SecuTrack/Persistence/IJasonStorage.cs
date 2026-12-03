using System;
using System.Collections.Generic;
using System.Text;

using System.Text.Json;

namespace SecuTrack.Persistence;

public class JsonStorage : IJsonStorage
{
    private const string Carpeta = "data";

    public List<T> Cargar<T>(string nombreArchivo)
    {
        var ruta = Path.Combine(Carpeta, nombreArchivo);
        if (!File.Exists(ruta)) return new List<T>();

        var json = File.ReadAllText(ruta);
        if (string.IsNullOrWhiteSpace(json)) return new List<T>();

        return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }

    public void Guardar<T>(string nombreArchivo, List<T> datos)
    {
        Directory.CreateDirectory(Carpeta);
        var ruta = Path.Combine(Carpeta, nombreArchivo);
        var json = JsonSerializer.Serialize(datos, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(ruta, json);
    }
}