using Asp.Versioning;
using DemoProject.Domain.Dtos;
using DemoProject.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace DemoProject.App.V1.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]/[action]")]
    [ApiVersion("1.0", Deprecated = true)]
    public class AccountController : Controller
    {
        private readonly IAuthServices _authServices;
        public AccountController(IAuthServices authServices)
        {
            _authServices = authServices;
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegistrationDto payload, [FromServices] IMemoryCache cache)
        {
            cache.Set(payload!.UserName!, payload);
            var response = await _authServices.Register(payload);
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.Message);
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto payload, [FromServices] IMemoryCache cache)
        {
            cache.TryGetValue<LoginDto>(payload.UserName, out var previousRecord);
            var response = await _authServices.Login(payload);
            cache.Set(payload!.UserName!, payload, TimeSpan.FromMinutes(1));
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
    }
}
