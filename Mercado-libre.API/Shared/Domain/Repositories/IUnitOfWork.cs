namespace Mercado_libre.API.Shared.Domain.Repositories;

public interface IUnitOfWork
{
    Task CompleteAsync();
}