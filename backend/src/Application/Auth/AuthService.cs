namespace AO3W.Application.Auth;

public class AuthService : IAuthService
{
  private readonly IUserRepository _users;
  private readonly IPasswordHasher _hasher;
  private readonly ITokenService _tokens;


  public AuthService(
      IUserRepository userRepository,
      IPasswordHasher passwordHasher,
      ITokenService tokenService)
  {
    this._users = userRepository;
    this._hasher = passwordHasher;
    this._tokens = tokenService;
  }

  public async Task<AuthResult> RegisterAsync(
      RegisterRequest request,
      CancellationToken t = default)
  {
    throws NotImplementedException();
  }
  
  public async Task<AuthResult> LognAsync(
      LoginRequest request,
      CancellationToken ct = default)
  {
    throws NotImplementedException();
  }
}
