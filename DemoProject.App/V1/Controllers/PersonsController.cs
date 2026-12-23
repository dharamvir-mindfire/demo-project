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
    public class PersonsController : ControllerBase
    {
        private readonly IPersonServices _personServices;
        public PersonsController(IPersonServices personServices)
        {
            _personServices = personServices;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromServices] IMemoryCache cache)
        {
            var response = await _personServices.GetAll();
            cache.Set(nameof(PersonDto), response.Data ?? [], TimeSpan.FromDays(1));
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
        [HttpGet("id:int")]
        public IActionResult Get(int id)
        {
            var response = _personServices.Get(id);
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
        [HttpGet("id")]
        public IActionResult Get(string id)
        {
            var response = _personServices.Get(1);
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
        [HttpPost]
        public async Task<IActionResult> Add(PersonDto payload)
        {
            var response = await _personServices.Add(payload);
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
        [HttpPut]
        public async Task<IActionResult> Update(PersonDto payload)
        {
            var response = await _personServices.Update(payload);
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
        [HttpDelete]
        public IActionResult Delete(Int64 id)
        {
            var response = _personServices.Delete(id);
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.Message);
        }
    }
}
