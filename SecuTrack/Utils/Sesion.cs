using System;
using System.Collections.Generic;
using System.Text;

using SecuTrack.Entities;

namespace SecuTrack.Utils;

public static class Sesion
{
    public static Usuario? UsuarioActual { get; set; }
    public static bool EsAdministrador =>
        UsuarioActual?.Rol == Enums.RolUsuario.Administrador;
}