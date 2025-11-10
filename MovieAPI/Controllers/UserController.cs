using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyWebApplication.Models.Requests;
using MyWebApplication.Models.Users;
using MyWebApplication.Repositories;
using MyWebApplication.Services;

namespace MyWebApplication.Controllers;
[Authorize]
[Route("[controller]/")]
//[Authorize]
public class UserController: ControllerBase
{
    private readonly UserService _userService;

    public UserController(UserService userService)
    {
        _userService = userService;
    }
    
    [HttpPost("GetUser")]
    public async Task<UserModel> GetUser(GetUserRequest request)
    {
        return await _userService.GetUser(request.Id);
    }
    
    
    [HttpPost("GetUserByToken")]
    public async Task<UserModel> GetUserByToken()
    {
        string token = HttpContext.Request.Headers.Authorization.ToString();
        string userId = HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value;
        return await _userService.GetUser(uint.Parse(userId));
    }

    [HttpPost("GetAllUsers")]
    public async Task<List<UserModel>> GetAllUsers()
    {
        return await _userService.GetAllUsers();
    }
    
    [AllowAnonymous]
    [HttpPost("AddUser")]
    public async Task<IActionResult> AddUser(AddUserRequest request)
    {
        try
        {
            var user = await _userService.AddUser(request);
            var token = _userService.GenerateJwtToken(user);
            return Ok(new { user = user, token });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to register", error = ex.InnerException });
        }
        
    }

    [HttpPost("UpdateUser")]
    public async Task<UserModel> UpdateUser(UserModel model)
    {
        return await _userService.UpdateUser(model);
    }

    [HttpPost("DeleteUser")]
    public async Task DeleteUser(uint Id)
    {
        await _userService.DeleteUser(Id);
    }
    [AllowAnonymous]
    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody]LoginRequest request)
    {
        try
        {
            var loggedInUser = await _userService.Login(request);
            var token = await _userService.GenerateJwtToken(loggedInUser);
            return Ok(new { user = loggedInUser, token});
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Failed to login", error = ex.InnerException });
        }
    }
}