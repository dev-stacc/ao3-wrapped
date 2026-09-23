namespace AO3W.Application.Auth;

public record RegisterRequest(string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(long UserId, string Email, string AccessToken, DateTimeOffset ExpiresAt);

public record AuthResult(bool Succeeded, AuthResponse? Response, AuthError? Error)
{
  public static AuthResult Success(AuthResponse r) => new(true, r, null);
  public static AuthResult Fail(AuthError e) => new(false, null, e);
}

public enum AuthError { InvalidCredentials, EmailTaken }
