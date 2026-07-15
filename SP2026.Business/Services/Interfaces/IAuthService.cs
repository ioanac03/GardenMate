using SP2026.Business.Models;
using Microsoft.AspNetCore.Identity.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface IAuthService
    {
        public Task<AuthResponseModel?> Register(RegisterRequestModel request);
        public Task<AuthResponseModel?> Login(LoginRequestModel request);
        public Task<AuthResponseModel?> Refresh();
        public bool Logout(Guid userId);
    }
}
