using RentACarAPI.Application.Users.Contracts;

namespace RentACarAPI.Application.Users;

public interface IUserService
{
    Task<MeResponse> GetMeAsync(int userId, CancellationToken cancellationToken);
}
