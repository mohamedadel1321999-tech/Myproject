using Microsoft.AspNetCore.Identity;
using MyStore.Shared.DTO;
using MyStoreBL.Services.Abstraction;
using MyStoreDaL.Entites;
using System.Security.Claims;

public class AccountService : IAccountService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;

    public AccountService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<UserDto> GetUserInfo(ClaimsPrincipal user)
    {
        var appUser = await _userManager.GetUserAsync(user);
        if (appUser == null) return null;

        return new UserDto
        {
            Email = appUser.Email,
            DisplayName = appUser.DisplayName,
            Token = "" // لو عايز JWT تضيف هنا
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

        await _signInManager.SignInAsync(user, isPersistent: false);

        return new UserDto
        {
            Email = user.Email,
            DisplayName = user.DisplayName,
            Token = ""
        };
    }
}
