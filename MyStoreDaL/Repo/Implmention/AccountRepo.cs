using Microsoft.AspNetCore.Identity;
using MyStoreDaL.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using MyStoreDaL.Entites;
using MyStore.Shared.DTO;
using System.Security.Claims;

namespace MyStoreDaL.Repo.Implmention
{
    public class AccountRepo : IAccountRepo
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountRepo(UserManager<AppUser> userManager,
                           SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<UserDto> GetUserInfo(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            return new UserDto
            {
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = ""
            };
        }

        public async Task<UserDto> Register(RegisterDto registerDto)
        {
            var user = new AppUser
            {
                DisplayName = registerDto.DisplayName,
                Email = registerDto.Email,
                UserName = registerDto.Email
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded) return null;

            await _signInManager.SignInAsync(user, isPersistent: false);

            return new UserDto
            {
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = ""
            };
        }

        public async Task<UserDto> Login(Login loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null) return null;

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
            if (!result.Succeeded) return null;

            return new UserDto
            {
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = ""
            };
        }
    }
}
