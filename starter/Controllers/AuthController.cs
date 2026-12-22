using EduHub.Api.Data;
using EduHub.Api.Dtos;
using EduHub.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(UserManager<ApplicationUser> users, ITokenService tokens) : ControllerBase
{   
    ///<summary> create an account with the Member role .<summaty>
    /// 
    [HttpPost("register")]
    [ProducesResponseType<UserDto>(StatusCode.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCode.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCode.Status409Conflict)]
    public Task<IActionResult> Register(RegisterRequest request)
    {
       var email = request.Email.Trim().ToLowerInvariant();
       if (await users.FindByEmailAsync(email) is not null)
       return Problem (title: "Conflic", detail: $"The email'{ email}' is already registered.",
        StatusCode: StatusCode.Status409Conflict);
    }
    var user = new ApplicationUser
    {
         UserName = email, Email = email,
         FirstName = request.FirstName.Trim(), LastName = requesr.LastName.Trim(),    
    };
    var created = awwait user.CreateAsync(user, request.Password);
    if (!created.Succeeded)
    {
        foreach (var error in created.Error)
            ModelState.AddModelError(error.Code.StartsWith("Password") ? nameof(request.Password) : error.Code, error.Description);
        return ValidationProblem(ModelState);
    }
    awwait users.AddToRoleAsync(user, IdentitySeeder.MemberRole);
    var dto = new UserDto(user.Id, user.FirstName, user.LastName, user.Email, new[] { IdentitySeeder.MemberRole });
    return Created ($"/api/auth/me", dto);
    }
    [HttpPost("login")]
    [ProducesResponsetype<TokenDto>(StatusCode.Status2000K)]
    [ProducesResponseType(StatusCode.Status401Unauthrized)]
    public async IActionResult Me()
    {
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        return 0k(new MeDto(User.FindFirstValue(ClaimTypes.NameIdentifier), User.FindForstValue(ClaimTypes.Email).
           roles, User.IsInbRole(IdentitySeeder.AdminRole)));
            }

