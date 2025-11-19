using Zara.Clothing.Domain.Model.ValueObjects;

namespace Zara.Clothing.Domain.Model.Commands;

/// <summary>
/// Command for creating a new clothing item.
/// </summary>
/// <param name="Name">The clothing name (required, maximum 100 characters).</param>
/// <param name="CategoryId">The category identifier (required, must correspond to an existing category).</param>
/// <param name="Price">The clothing price (required, must be greater than zero).</param>
/// <param name="Stock">The stock quantity (required, must be non-negative).</param>
/// <param name="Size">The clothing size (required, restricted by ESize).</param>
/// <param name="Color">The clothing color (required, maximum 30 characters).</param>
/// <param name="ClothingState">The clothing state (required, restricted by EClothingState).</param>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public record CreateClothingCommand(
    string Name,
    int CategoryId,
    decimal Price,
    int Stock,
    ESize Size,
    string Color,
    EClothingState ClothingState);

