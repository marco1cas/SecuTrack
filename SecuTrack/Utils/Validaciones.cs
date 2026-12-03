using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Utils;

public static class Validaciones
{
    public static bool EsCorreoValido(string correo) =>
        !string.IsNullOrWhiteSpace(correo)
        && correo.Contains('@')
        && correo.Contains('.');

    public static bool EsPasswordSegura(string pwd) =>
        !string.IsNullOrWhiteSpace(pwd)
        && pwd.Length >= 8
        && pwd.Any(char.IsUpper)
        && pwd.Any(char.IsDigit);
}