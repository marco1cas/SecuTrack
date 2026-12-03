using System;
using System.Collections.Generic;
using System.Text;

namespace SecuTrack.Security;

public interface IHashService
{
    string Hash(string password);
    bool Verificar(string password, string hashGuardado);
}