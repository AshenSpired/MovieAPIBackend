namespace MyWebApplication.Models.Requests;

public class AddUserRequest
{
    public string Firstname { get; set; }
    
    public string Lastname { get; set; }
    
    public string Patronymic { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}