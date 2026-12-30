using E_CommerceApp.DTO;

namespace E_CommerceApp.IService
{
    public interface IAuth
    {
        public string GenerateToken(string username, string password);
        Tuple<int, string> LoginUser(UserDto userDto);
        Tuple<int, string> CreateUser(UserDto userDto);
    }
}
