using E_CommerceApp.DTO;
using E_CommerceApp.IService;
using E_CommerceApp.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace E_CommerceApp.BAL
{
    public class AuthOperation(E_CommereDBContext e_CommereDBContext, IConfiguration configuration) : IAuth
    {
        public async Task<string> GenerateToken(string username, string password)
        {

            var jwtSection = configuration.GetSection("Jwt");
            var secretKey = jwtSection["Key"]
                ?? throw new InvalidOperationException("Jwt:Key is not configured.");

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = username,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString(),
                ["name"] = username,
                ["username"] = username,
                ["role"] = "Admin",
                ["accesslevel"] = "FullAccess"
            };

            var expiryMinutes = jwtSection.GetValue<int>("ExpiryMinutes", 30);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = jwtSection["Issuer"],
                Audience = jwtSection["Audience"],
                Claims = claims,
                NotBefore = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddMinutes(expiryMinutes),
                SigningCredentials = credentials
            };

            var tokenHandler = new JsonWebTokenHandler();
            return tokenHandler.CreateToken(tokenDescriptor);
        }
        public async Task<Tuple<int, string>> LoginUser(UserDto userDto)
        {
            try
            {
                var user = e_CommereDBContext.Users.FirstOrDefault<User>(x => x.Email == userDto.Email);
                if (user == null)
                {
                    return new Tuple<int, string>(0, "User Not Found");

                }
                else if (user.Password != userDto.Password)
                {
                    return new Tuple<int, string>(0, "Invalid Password");
                }
                else
                {
                    var token = await GenerateToken(userDto.Email, userDto.Password);
                    return new Tuple<int, string>(1, token);
                }
            }
            catch (Exception ex)
            {
                return new Tuple<int, string>(0, ex.Message);
            }
        }
        public async Task<Tuple<int, string>> CreateUser(UserDto userDto)
        {
            try
            {
                var user = e_CommereDBContext.Users.FirstOrDefault<User>(x => x.Email == userDto.Email);
                if (user != null)
                {
                    return new Tuple<int, string>(0, "User Already Exists");
                }
                else
                {
                    User newUser = new User()
                    {
                        Email = userDto.Email,
                        Password = userDto.Password,
                        Name = userDto.Name
                    };
                    e_CommereDBContext.Users.Add(newUser);
                    await e_CommereDBContext.SaveChangesAsync();
                    return new Tuple<int, string>(1, "User Created Successfully");
                }
            }
            catch (Exception ex)
            {
                return new Tuple<int, string>(0, ex.Message);
            }
        }
    }
}
