using Mercado_libre.API.PremiumOrder.Domain.Model.Command;
using Mercado_libre.API.PremiumOrder.Domain.Repositories;
using Mercado_libre.API.PremiumOrder.Domain.Services.Command;
using Mercado_libre.API.PremiumOrder.Infrastructure.presistence.EFC.Repositories;
using Mercado_libre.API.Shared.Domain.Repositories;

namespace Mercado_libre.API.PremiumOrder.Application.Internal.Command;

public class PremiumOrderCommandService(
    IUnitOfWork unitOfWork, 
    IPremiumOrderRepository premiumOrderRepository
    ): IPremiumOrderCommandService
{
    public async Task<Domain.Model.Aggregate.PremiumOrder?> Handle(CreatePremiumOrderCommand premiumOrderCommand)
    {
        var premiumOrder = new Domain.Model.Aggregate.PremiumOrder(premiumOrderCommand);
        await premiumOrderRepository.AddAsync(premiumOrder);
        await unitOfWork.CompleteAsync();
        return premiumOrder;

    }
}