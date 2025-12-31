using RentACarAPI.Application.TariffPlans.Contracts;

namespace RentACarAPI.Application.TariffPlans;

public interface ITariffPlanService
{
    Task<IReadOnlyCollection<TariffPlanResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<TariffPlanResponse> CreateAsync(CreateTariffPlanRequest request, CancellationToken cancellationToken);
    Task AssignToCarAsync(int carId, int tariffPlanId, CancellationToken cancellationToken);
    Task UnassignFromCarAsync(int carId, int tariffPlanId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<TariffPlanResponse>> GetForCarAsync(int carId, CancellationToken cancellationToken);
}
