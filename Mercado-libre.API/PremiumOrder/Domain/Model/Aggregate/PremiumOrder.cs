using Mercado_libre.API.PremiumOrder.Domain.Model.Command;
using Mercado_libre.API.PremiumOrder.Domain.Model.ValueObjects;

namespace Mercado_libre.API.PremiumOrder.Domain.Model.Aggregate;

public class PremiumOrder
{
    public long Id { get; private set; }
    public long OrderId { get; private set; }
    public Email Email { get; private set; }
    public long ProductId { get; private set; }
    public EShippingType EShippingType { get; private set; }
    public bool WareHouse { get; private set; }

    protected PremiumOrder()
    {
        this.Email = new Email("");
    }

    public PremiumOrder(CreatePremiumOrderCommand premiumOrderCommand)
    {
        this.OrderId = premiumOrderCommand.OrderId;
        this.Email = premiumOrderCommand.Email;
        this.ProductId = premiumOrderCommand.ProductId;
        this.EShippingType = premiumOrderCommand.ShippingType;
        this.WareHouse = premiumOrderCommand.WareHouse;
    }
}