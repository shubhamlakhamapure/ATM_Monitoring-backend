using ATMMonitoring.Data;
using ATMMonitoring.Data.IRepository;
using ATMMonitoring.Models.DTOs.Auth;
using ATMMonitoring.Models.DTOs.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace ATMMonitoring.WebApp.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }



        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<Object> Login(LoginVm model)
        {

            try
            {
                if (model.Username.Equals("Admin", StringComparison.OrdinalIgnoreCase) && model.Password.Equals("admin", StringComparison.OrdinalIgnoreCase))
                {

                    var obj = new APIResponse
                    {
                        isSuccess = true,
                        token = _authService.GenerateToken(model.Username, "admin", "1"),
                        data = JsonConvert.SerializeObject(model.Username),
                        message = new  List<string>()

                    };
                    return obj;
                }
                else if (model.Username.Equals("Manager", StringComparison.OrdinalIgnoreCase) && model.Password.Equals("Manager", StringComparison.OrdinalIgnoreCase))
                {

                    var obj = new APIResponse
                    {
                        isSuccess = true,
                        token = _authService.GenerateToken(model.Username, "manager", "2"),
                        data = JsonConvert.SerializeObject(model.Username),
                        message = new List<string>()

                    };
                }
                else if (model.Username.Equals("support", StringComparison.OrdinalIgnoreCase) && model.Password.Equals("support", StringComparison.OrdinalIgnoreCase))
                {
                    return new APIResponse
                    {
                        isSuccess = true,
                        token = _authService.GenerateToken(model.Username, "support", "3"),
                        data = JsonConvert.SerializeObject(model.Username),
                        message = new List<string>()

                    };
                }
                return new
                {
                    isSuccess = false,
                    token = string.Empty,
                    username = model.Username
                };

            }
            catch (Exception)
            {

                throw;
            }
        }


        //[Authorize]
        [HttpGet("")]
        public IActionResult Test()
        {
            return Ok("test");
        }

    }
}
