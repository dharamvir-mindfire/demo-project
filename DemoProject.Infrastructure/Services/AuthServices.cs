using DemoProject.Data.Models;
using DemoProject.Domain.Dtos;
using DemoProject.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace DemoProject.Infrastructure.Services;

public class AuthServices : IAuthServices
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuthHelpers _authHelpers;

    public AuthServices(UserManager<ApplicationUser> userManager, IAuthHelpers authHelpers)
    {
        _userManager = userManager;
        _authHelpers = authHelpers;
    }

    public async Task<ResponseDto> Register(RegistrationDto payload)
    {
        if (payload is null)
        {
            return new ResponseDto { StatusCode = 400, Message = "Registration payload is required." };
        }

        var user = new ApplicationUser
        {
            FullName = payload.FullName,
            UserName = string.IsNullOrWhiteSpace(payload.UserName) ? payload.Email : payload.UserName,
            Email = payload.Email,
            PhoneNumber = payload.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, payload.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            return new ResponseDto { StatusCode = 400, Message = errors };
        }

        return new ResponseDto { StatusCode = 200, Message = "User registered successfully." };
    }

    public async Task<ResponseDto> Login(LoginDto payload)
    {
        if (payload is null)
        {
            return new ResponseDto { StatusCode = 400, Message = "Login payload is required." };
        }

        var user = await _userManager.FindByNameAsync(payload.UserName);
        if (user is null)
        {
            return new ResponseDto { StatusCode = 404, Message = "User not found." };
        }

        var passwordValid = await _userManager.CheckPasswordAsync(user, payload.Password);
        if (!passwordValid)
        {
            return new ResponseDto { StatusCode = 401, Message = "Invalid credentials." };
        }

        var roles = await _userManager.GetRolesAsync(user);
        var token = _authHelpers.GenerateJWTToken(new TokenGenerateDto
        {
            Id = user.Id,
            UserName = user.UserName ?? string.Empty,
            Role = roles.FirstOrDefault() ?? "Customer"
        });

        return new ResponseDto
        {
            StatusCode = 200,
            Message = "Login successful.",
            Data = new { Token = token, UserName = user.UserName }
        };
    }
}
