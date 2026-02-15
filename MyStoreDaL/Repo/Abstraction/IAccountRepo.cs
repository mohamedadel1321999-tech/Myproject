
namespace MyStoreDaL.Repo.Abstraction
{
    public interface IAccountRepo
    {
        Task<UserDto> GetUserInfo(string userId);
        Task<UserDto> Register(RegisterDto registerDto);
        Task<UserDto> Login(Login loginDto);
    }
}
