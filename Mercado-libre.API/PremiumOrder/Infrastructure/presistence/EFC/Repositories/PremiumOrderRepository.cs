using Mercado_libre.API.PremiumOrder.Domain.Repositories;
using Mercado_libre.API.Shared.Infrastructure.Persistence.EFC;
using Mercado_libre.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace Mercado_libre.API.PremiumOrder.Infrastructure.presistence.EFC.Repositories;

public class PremiumOrderRepository(AppDbContext appDbContext): BaseRepository<Domain.Model.Aggregate.PremiumOrder>(appDbContext), IPremiumOrderRepository
{
    
}