namespace AO3W.Application.Auth;
using AO3W.Domain.Entities;

public interface IUserRepository
{
  Task<User?> FindByEmailAsync(string email, CancellationToken ct = default);
  Task<bool> EmailExistsAsync(string email, CacellationToken ct = default);
  Task AddAsync(User user, CancellationToken ct = default);
}
