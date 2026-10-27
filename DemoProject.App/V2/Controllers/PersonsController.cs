using Asp.Versioning;
using DemoProject.Domain.Dtos;
using DemoProject.Domain.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DemoProject.App.V2.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]/[action]")]
    [ApiVersion("2.0")]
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
        public IActionResult GetAll()
        {
            var response = _personServices.GetAll();
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
        [HttpGet]
        public IActionResult Get(int id)
        {
            var response = _personServices.Get(id);
            return new JsonResult(response);
        }
        [HttpPost]
        public IActionResult Add(PersonDto payload)
        {
            var response = _personServices.Add(payload);
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
        [HttpPut]
        public IActionResult Update(PersonDto payload)
        {
            var response = _personServices.Update(payload);
            Response.StatusCode = response.StatusCode;
            return new JsonResult(response.StatusCode == 200 ? response.Data : response.Message);
        }
        [HttpDelete]
        public IActionResult Delete(Int64 id)
        {
            var response = _personServices.Delete(id);
            return new JsonResult(response);
        }
    }
}
