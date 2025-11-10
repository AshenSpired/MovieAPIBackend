using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace MyWebApplication.Models.Users;

[Table("users")]
public class UserModel
{
    
    public uint Id { get; set; }
    
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Patronymic { get; set; }
    
    public uint RoleId { get; set; }
    
    [ForeignKey(nameof(RoleId))]
    public RoleModel Role { get; set; }
    
    [JsonIgnore]
    public string Login { get; set; }
    
    [JsonIgnore]
    public string Password { get; set; }
}