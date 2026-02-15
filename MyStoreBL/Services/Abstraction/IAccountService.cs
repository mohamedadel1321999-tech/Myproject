using MyStore.Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreBL.Services.Abstraction
{
    public interface IAccountService
    {
        Task<UserDto> GetUserInfo(ClaimsPrincipal user);
        Task<UserDto> Register(RegisterDto registerDto);
        Task<UserDto> Login(Login loginDto);
    }

}
