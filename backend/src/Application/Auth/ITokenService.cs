namespace AO3W.Application.Auth;
using AO3W.Domain.Entities;


public interface ITokenService
{
  string CreateAccessToken(User user, out DateTimeOffset expiresAt);
}
