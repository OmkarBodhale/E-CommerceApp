using E_CommerceApp.DTO;
using E_CommerceApp.IService;
using E_CommerceApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuth auth) : ControllerBase
    {
        [HttpPost("Login")]
        public ResponsePayLoad LoginUser([FromBody] UserDto userDto)
        {
            var result = auth.LoginUser(userDto);
            if (result.Item1 == 1)
            {
                return new ResponsePayLoad
                {
                    statusCode = "200",
                    jsonData = result.Item2
                };
            }
            else
            {
                return new ResponsePayLoad
                {
                    statusCode = "400",
                    statusMessage = result.Item2
                };
            }
        }
        [HttpPost("CreateUser")]
        public ResponsePayLoad CreateUser([FromBody] UserDto userDto)
        {
            var result = auth.CreateUser(userDto);
            if (result.Item1 == 1)
            {
                return new ResponsePayLoad
                {
                    statusCode = "200",
                    statusMessage = result.Item2
                };
            }
            else
            {
                return new ResponsePayLoad
                {
                    statusCode = "400",
                    statusMessage = result.Item2
                };
            }
        }
    }
}
