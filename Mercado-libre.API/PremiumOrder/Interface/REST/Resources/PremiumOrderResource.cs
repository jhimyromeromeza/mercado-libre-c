namespace Mercado_libre.API.PremiumOrder.Interface.REST.Resources;

public record PremiumOrderResource(
    long Id,
    string Email, 
    long ProductId, 
    string ShippingType
    );