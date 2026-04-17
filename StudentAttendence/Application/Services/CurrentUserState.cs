namespace StudentAttendence.Application.Services;

public class CurrentUserState
{
    public int? UserId { get; set; }
    public string? Role { get; set; }
    
    public bool IsLoggedIn => UserId.HasValue && !string.IsNullOrEmpty(Role);
    
    public void Login(int userId, string role)
    {
        UserId = userId;
        Role = role;
    }
    
    public void Logout()
    {
        UserId = null;
        Role = null;
    }
}
