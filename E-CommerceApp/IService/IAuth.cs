using E_CommerceApp.DTO;

namespace E_CommerceApp.IService
{
    public interface IAuth
    {
        public Task<string> GenerateToken(string username, string password);
        public Task<Tuple<int, string>> LoginUser(UserDto userDto);
        public Task<Tuple<int, string>> CreateUser(UserDto userDto);
    }
}
