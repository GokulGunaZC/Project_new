using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Project_new.Models.DTO;
using Project_new.Repositories;

namespace Project_new.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser>  userManager;
        private readonly ITokenGeneration tokenGeneration;

        public AuthController(UserManager<IdentityUser> userManager,ITokenGeneration tokenGeneration) 
        {
            this.userManager = userManager;
            this.tokenGeneration = tokenGeneration;
        }
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO)
        {
            var identitycheck = new IdentityUser
            {
                UserName = registerDTO.UserName,
                Email = registerDTO.UserName,
            };
            var check = await userManager.CreateAsync(identitycheck,registerDTO.Password);
            if (check.Succeeded)
            {
                if (registerDTO.Roles != null && registerDTO.Roles.Any())
                {
                    check = await userManager.AddToRolesAsync(identitycheck, registerDTO.Roles);
                    if (check.Succeeded)
                    {
                        return Ok("User registered successfully");
                    }

                    else if(!check.Succeeded)  return BadRequest("Error in the assignment of roles");
                }
            }
            if (!check.Succeeded) return BadRequest(check.Errors);
            return BadRequest("Something went wrong");
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            var check = await userManager.FindByEmailAsync(loginDTO.userName);
            if (check != null)
            {
                var check1 = await userManager.CheckPasswordAsync(check,loginDTO.password);
                if (check1)
                {
                    var roles = await userManager.GetRolesAsync(check);
                    if(roles != null)
                    {

                        var jwt = tokenGeneration.LoginUser(check, [.. roles]);
                        var res = new JwtDTO
                        {
                            JWT = jwt,
                        };
                        return Ok(res);
                    }
                }
            }
            return BadRequest("User Not Found please create the user");
        }
    }
}
