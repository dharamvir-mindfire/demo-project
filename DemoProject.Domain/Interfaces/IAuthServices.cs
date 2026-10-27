using DemoProject.Domain.Dtos;

namespace DemoProject.Domain.Interfaces
{
    public interface IAuthServices
    {
        Task<ResponseDto> Register(RegistrationDto payload);
        Task<ResponseDto> Login(LoginDto payload);
    }
}
