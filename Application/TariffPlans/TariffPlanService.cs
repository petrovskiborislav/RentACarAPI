using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using RentACarAPI.Application.Abstractions;
using RentACarAPI.Application.TariffPlans.Contracts;

namespace RentACarAPI.Application.TariffPlans;

public sealed class TariffPlanService : ITariffPlanService
{
    private readonly IAppDbContext _dbContext;

    public TariffPlanService(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<TariffPlanResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.TariffPlans
            .AsNoTracking()
            .OrderBy(t => t.Id)
            .Select(t => new TariffPlanResponse(t.Id, t.Name, t.DailyPrice, t.WeeklyPrice, t.MonthlyPrice, t.MileageLimitPerDay, t.ExtraKmPrice))
            .ToListAsync(cancellationToken);
    }

    public async Task<TariffPlanResponse> CreateAsync(CreateTariffPlanRequest request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        var exists = await _dbContext.TariffPlans.AnyAsync(t => t.Name == name, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Tariff plan with the same name already exists.");
        }

        var entity = new TariffPlan
        {
            Name = name,
            DailyPrice = request.DailyPrice,
            WeeklyPrice = request.WeeklyPrice,
            MonthlyPrice = request.MonthlyPrice,
            MileageLimitPerDay = request.MileageLimitPerDay,
            ExtraKmPrice = request.ExtraKmPrice
        };

        _dbContext.TariffPlans.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new TariffPlanResponse(entity.Id, entity.Name, entity.DailyPrice, entity.WeeklyPrice, entity.MonthlyPrice, entity.MileageLimitPerDay, entity.ExtraKmPrice);
    }

    public async Task AssignToCarAsync(int carId, int tariffPlanId, CancellationToken cancellationToken)
    {
        var car = await _dbContext.Cars
            .Include(c => c.TariffPlans)
            .FirstOrDefaultAsync(c => c.Id == carId, cancellationToken);

        if (car is null)
        {
            throw new InvalidOperationException("Car not found.");
        }

        var tariff = await _dbContext.TariffPlans.FirstOrDefaultAsync(t => t.Id == tariffPlanId, cancellationToken);
        if (tariff is null)
        {
            throw new InvalidOperationException("Tariff plan not found.");
        }

        if (car.TariffPlans.Any(t => t.Id == tariffPlanId))
        {
            return;
        }

        car.TariffPlans.Add(tariff);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UnassignFromCarAsync(int carId, int tariffPlanId, CancellationToken cancellationToken)
    {
        var car = await _dbContext.Cars
            .Include(c => c.TariffPlans)
            .FirstOrDefaultAsync(c => c.Id == carId, cancellationToken);

        if (car is null)
        {
            throw new InvalidOperationException("Car not found.");
        }

        var existing = car.TariffPlans.FirstOrDefault(t => t.Id == tariffPlanId);
        if (existing is null)
        {
            return;
        }

        car.TariffPlans.Remove(existing);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<TariffPlanResponse>> GetForCarAsync(int carId, CancellationToken cancellationToken)
    {
        var carExists = await _dbContext.Cars.AnyAsync(c => c.Id == carId, cancellationToken);
        if (!carExists)
        {
            throw new InvalidOperationException("Car not found.");
        }

        return await _dbContext.Cars
            .AsNoTracking()
            .Where(c => c.Id == carId)
            .SelectMany(c => c.TariffPlans)
            .OrderBy(t => t.Id)
            .Select(t => new TariffPlanResponse(t.Id, t.Name, t.DailyPrice, t.WeeklyPrice, t.MonthlyPrice, t.MileageLimitPerDay, t.ExtraKmPrice))
            .ToListAsync(cancellationToken);
    }
}
