using Zara.Clothing.Domain.Model.Aggregates;
using Zara.Clothing.Domain.Model.Commands;
using ClothingAggregate = Zara.Clothing.Domain.Model.Aggregates.Clothing;

namespace Zara.Clothing.Domain.Services;

/// <summary>
/// Service interface for handling clothing commands.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public interface IClothingCommandService
{
    /// <summary>
    /// Handles the creation of a new clothing item.
    /// </summary>
    /// <param name="command">The command containing clothing data.</param>
    /// <returns>The created clothing item, or null if creation failed.</returns>
    Task<ClothingAggregate?> Handle(CreateClothingCommand command);
}

