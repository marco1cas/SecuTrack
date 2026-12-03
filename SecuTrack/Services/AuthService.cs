using SecuTrack.Entities;
using SecuTrack.Repositories;
using SecuTrack.Security;

namespace SecuTrack.Services;

public class AuthService : IAuthService
{
    private readonly UsuarioRepository _usuarios;
    private readonly IHashService _hash;

    public AuthService(UsuarioRepository usuarios, IHashService hash)
    {
        _usuarios = usuarios;
        _hash = hash;
    }

    public Usuario? Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return null;

        var usuario = _usuarios.ObtenerPorUsername(username);
        if (usuario is null || !usuario.Activo) return null;
        if (!_hash.Verificar(password, usuario.PasswordHash)) return null;

        return usuario;
    }
}