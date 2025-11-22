using Mercado_libre.API.Shared.Domain.Repositories;
using Mercado_libre.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace Mercado_libre.API.Shared.Infrastructure.Persistence.EFC;

public class BaseRepository<TEntity>(AppDbContext appDbContext): IBaseRepository<TEntity> where TEntity : class
{
    public async Task AddAsync(TEntity entity)
    {
        await appDbContext.Set<TEntity>().AddAsync(entity);
    }

    public async Task<TEntity?> FindByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public void Update(TEntity entity)
    {
        throw new NotImplementedException();
    }
}