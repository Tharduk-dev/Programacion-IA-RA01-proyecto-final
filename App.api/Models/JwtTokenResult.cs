namespace App.api.Models;

public record JwtTokenResult(DateTime Expires, string SecurityToken);