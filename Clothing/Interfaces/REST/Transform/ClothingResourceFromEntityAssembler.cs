using Zara.Clothing.Domain.Model.Aggregates;
using Zara.Clothing.Interfaces.REST.Resources;
using ClothingAggregate = Zara.Clothing.Domain.Model.Aggregates.Clothing;

namespace Zara.Clothing.Interfaces.REST.Transform;

/// <summary>
/// Assembler for transforming Clothing entity to ClothingResource.
/// Transforms from Domain layer (Entity) to API layer (Resource).
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public static class ClothingResourceFromEntityAssembler
{
    /// <summary>
    /// Transforms a Clothing entity to a ClothingResource.
    /// </summary>
    /// <param name="entity">The entity to transform.</param>
    /// <returns>The resource created from the entity.</returns>
    public static ClothingResource ToResourceFromEntity(
        ClothingAggregate entity)
    {
        return new ClothingResource(
            entity.ClothingId,
            entity.Name,
            entity.CategoryId,
            entity.Price,
            entity.Stock,
            entity.Size,
            entity.Color,
            entity.ClothingState);
    }
}

