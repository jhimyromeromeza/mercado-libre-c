using System.Net.Mime;
using Mercado_libre.API.PremiumOrder.Application.Internal.Command;
using Mercado_libre.API.PremiumOrder.Domain.Model.Command;
using Mercado_libre.API.PremiumOrder.Domain.Model.ValueObjects;
using Mercado_libre.API.PremiumOrder.Domain.Services.Command;
using Mercado_libre.API.PremiumOrder.Interface.REST.Resources;
using Mercado_libre.API.PremiumOrder.Interface.REST.Transform;
using Microsoft.AspNetCore.Mvc;

namespace Mercado_libre.API.PremiumOrder.Interface.REST;

[ApiController]
[Route("/api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class PremiumOrderController(
    IPremiumOrderCommandService premiumOrderCommandService
    ): ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreatePremiumOrder([FromBody] CreatePremiumOrderCommandResource premiumOrderCommandResource)
    {
        var shippingType = (EShippingType)premiumOrderCommandResource.ShippingType;

        var commandPremiumOrder = new CreatePremiumOrderCommand(
            premiumOrderCommandResource.OrderId,
            new Email(premiumOrderCommandResource.Email),
            premiumOrderCommandResource.ProductId,
            shippingType,
            premiumOrderCommandResource.WareHouse
        );

        var result = await premiumOrderCommandService.Handle(commandPremiumOrder);

        if (result is null)
        {
            return BadRequest("No se pudo crear el orden premium");
        }
        
        return Ok(PremiumOrderResourceFromEntityAssembler.ToResourceFromEntity(result));
    }
}