using Microsoft.EntityFrameworkCore;
using RentACarAPI.Application.Abstractions;
using RentACarAPI.Application.Users.Contracts;

namespace RentACarAPI.Application.Users;

public sealed class UserService : IUserService
{
    private readonly IAppDbContext _dbContext;

    public UserService(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<MeResponse> GetMeAsync(int userId, CancellationToken cancellationToken)
    {
        var me = await _dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new MeResponse(
                u.Id,
                u.FullName,
                u.Email,
                u.Phone,
                u.DrivingLicenseNumber,
                u.IsActive))
            .FirstOrDefaultAsync(cancellationToken);

        if (me is null)
        {
            throw new UnauthorizedAccessException("User not found.");
        }

        return me;
    }
}
