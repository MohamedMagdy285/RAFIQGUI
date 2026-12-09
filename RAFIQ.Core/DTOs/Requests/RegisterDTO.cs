namespace RAFIQ.Core.DTOs.Requests;

public class RegisterDTO
{
    public string? UserName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? ConfirmPassword { get; set; }
}

