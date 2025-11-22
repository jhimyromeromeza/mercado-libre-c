using Mercado_libre.API.PremiumOrder.Interface.REST.Resources;

namespace Mercado_libre.API.PremiumOrder.Interface.REST.Transform;

public class PremiumOrderResourceFromEntityAssembler
{
    public static PremiumOrderResource ToResourceFromEntity(Domain.Model.Aggregate.PremiumOrder entity)
    {
        return new PremiumOrderResource(
            entity.Id,
            entity.Email.CustomerEmail,
            entity.ProductId,
            entity.EShippingType.ToString()
        );
    }
}