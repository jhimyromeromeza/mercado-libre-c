namespace Mercado_libre.API.PremiumOrder.Interface.REST.Resources;

public record CreatePremiumOrderCommandResource(
    long OrderId,
    string Email, 
    long ProductId, 
    int ShippingType,
    bool WareHouse
    );