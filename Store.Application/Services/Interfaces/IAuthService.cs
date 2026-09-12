using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Services.Interfaces
{
    public interface IAuthService
    {
        public bool Authenticate(string username, string password);
    }
}
