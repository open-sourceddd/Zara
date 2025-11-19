namespace Zara.Shared.Domain.Repositories;

/// <summary>
/// Unit of Work interface for managing database transactions.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public interface IUnitOfWork
{
    /// <summary>
    /// Completes the unit of work by saving all changes to the database.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task CompleteAsync();
}

