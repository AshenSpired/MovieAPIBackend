using System.ComponentModel.DataAnnotations.Schema;

namespace MyWebApplication.Models.Users;

[Table("roles")]
public class RoleModel
{
    public uint Id { get; set; }
    public string Name { get; set; }
}