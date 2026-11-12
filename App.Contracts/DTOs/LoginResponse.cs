namespace App.Contracts.DTOs;

public record LoginResponse(string Token, DateTime Expires);