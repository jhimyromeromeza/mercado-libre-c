using Mercado_libre.API.PremiumOrder.Domain.Model.Command;

namespace Mercado_libre.API.PremiumOrder.Domain.Services.Command;

public interface IPremiumOrderCommandService
{
    Task<Model.Aggregate.PremiumOrder?> Handle(CreatePremiumOrderCommand premiumOrderCommand);
}