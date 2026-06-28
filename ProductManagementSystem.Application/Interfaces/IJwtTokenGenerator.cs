using System;
using System.Collections.Generic;
using System.Text;

namespace ProductManagementSystem.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(string username);
        string GenerateRefreshToken();
    }
}
