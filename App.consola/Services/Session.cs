namespace App.consola.Services;

public class Session(string token, DateTime expires)
{
    public string? Token { get; } = (token ?? string.Empty).Trim();
    public DateTime Expires { get; } = expires.ToUniversalTime();
    public bool IsAuthenticated => !string.IsNullOrEmpty(Token) && DateTime.UtcNow < Expires;
}
