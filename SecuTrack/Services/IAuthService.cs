    using System;
using System.Collections.Generic;
using System.Text;

using SecuTrack.Entities;

namespace SecuTrack.Services;

public interface IAuthService
{
    Usuario? Login(string username, string password);
}