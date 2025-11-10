using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MyWebApplication.Enums;
using MyWebApplication.Models.Requests;
using MyWebApplication.Models.Users;
using MyWebApplication.Repositories;

namespace MyWebApplication.Services;

public class UserService
{
    private UserRepository _userRepository;
    private readonly IConfiguration _configuration;
    public UserService(UserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }
    
    public async Task<UserModel> GetUser(uint id)
    {
        return await _userRepository.GetUser(id);
    }

    public async Task<List<UserModel>> GetAllUsers()
    {
        return await _userRepository.GetAllUsers();
    }

    public async Task<UserModel> AddUser(AddUserRequest request)
    {
        var user = await _userRepository.GetUserByEmail(request.Email);
        if (user != null)
        {
            throw new Exception("Пользователь уже зарегистрирован.");
        }
        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

        UserModel model = new()
        {
            Login = request.Email,
            Firstname = request.Firstname,
            Lastname = request.Lastname,
            Password = hashedPassword,
            Patronymic = request.Patronymic,
            RoleId = (uint)RolesEnum.User
        };
        
        return await _userRepository.AddUser(model);
    }

    public async Task<UserModel> Login([FromBody] LoginRequest request)
    {
        UserModel user = await _userRepository.GetUserByEmail(request.Email);

        if (user != null && BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
        {
            return user;
        }
        else
        {
            throw new Exception("Invalid email or password");
        }
    }

    public async Task<string> GenerateJwtToken(UserModel user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var secretKey = _configuration["JwtSettings:SecretKey"];
        var key = Encoding.ASCII.GetBytes(secretKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Login),
                new Claim(ClaimTypes.Role, user.RoleId.ToString())
            }),
            Expires = DateTime.UtcNow.AddDays(1),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer = _configuration["JwtSettings:Issuer"],
            Audience = _configuration["JwtSettings:Audience"]
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public async Task<UserModel> UpdateUser(UserModel model)
    {
        return await _userRepository.UpdateUser(model);
    }

    public async Task DeleteUser(uint Id)
    {
        await _userRepository.DeleteUser(Id);
    }
}