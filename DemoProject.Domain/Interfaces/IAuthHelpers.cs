using DemoProject.Domain.Dtos;

namespace DemoProject.Domain.Interfaces
{
    public interface IAuthHelpers
    {
        string GenerateJWTToken(TokenGenerateDto user);
    }
}
