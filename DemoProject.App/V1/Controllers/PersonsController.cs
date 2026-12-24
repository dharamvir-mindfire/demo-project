using Asp.Versioning;
using DemoProject.Domain.Dtos;
using DemoProject.Domain.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace DemoProject.App.V1.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]/[action]")]
    [ApiVersion("1.0")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Authorize(Roles = "Customer")]
    public class TodosController : ControllerBase
    {
        private readonly ITodoServices _todoServices;
        public TodosController(ITodoServices todoServices)
        {
            _todoServices = todoServices;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromServices] IMemoryCache cache)
        {
            var response = await _todoServices.GetAll();
            cache.Set(nameof(TodoDto), response.Data ?? [], TimeSpan.FromDays(1));
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
        [HttpGet("id:int")]
        public IActionResult Get(int id)
        {
            var response = _todoServices.Get(id);
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
        [HttpGet("id")]
        public IActionResult Get(string id)
        {
            var response = _todoServices.Get(1);
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
        [HttpPost]
        public async Task<IActionResult> Add(TodoDto payload)
        {
            var response = await _todoServices.Add(payload);
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
        [HttpPut]
        public async Task<IActionResult> Update(TodoDto payload)
        {
            var response = await _todoServices.Update(payload);
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var response = await _todoServices.Delete(id);
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.Message);
        }
    }
}
