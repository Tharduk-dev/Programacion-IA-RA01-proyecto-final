namespace App.Contracts.DTOs;

public class LoginRequest
{
    public string Password { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
}