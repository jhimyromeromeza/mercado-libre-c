using Mercado_libre.API.PremiumOrder.Domain.Model.ValueObjects;

namespace Mercado_libre.API.PremiumOrder.Domain.Model.Command;

public record CreatePremiumOrderCommand(
    long OrderId,
    Email Email, 
    long ProductId, 
    EShippingType ShippingType,
    bool WareHouse
    );