using Mercado_libre.API.Shared.Domain.Repositories;
using Mercado_libre.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace Mercado_libre.API.Shared.Infrastructure.Persistence.EFC;

public class UnitOfWork(AppDbContext appDbContext): IUnitOfWork
{
    public async Task CompleteAsync()
    {
        await appDbContext.SaveChangesAsync();
    }
}