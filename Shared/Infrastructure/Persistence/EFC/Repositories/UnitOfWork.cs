using Zara.Shared.Domain.Repositories;
using Zara.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace Zara.Shared.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Unit of Work implementation for managing database transactions using Entity Framework Core.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    /// <inheritdoc />
    public async Task CompleteAsync()
    {
        await context.SaveChangesAsync();
    }
}

