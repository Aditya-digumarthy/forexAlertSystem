// Simple DTO that the client sends in POST /api/auth/login
namespace ForexAlertSystem.Models;

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}