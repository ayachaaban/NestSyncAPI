namespace NestSyncAPI.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "parent";
    //eza 3ana emkeniye ykoun null we put ?

    public string? Group { get; set; }

}
