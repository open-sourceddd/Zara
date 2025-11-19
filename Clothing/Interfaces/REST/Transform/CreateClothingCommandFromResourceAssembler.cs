using Zara.Clothing.Domain.Model.Commands;
using Zara.Clothing.Interfaces.REST.Resources;

namespace Zara.Clothing.Interfaces.REST.Transform;

/// <summary>
/// Assembler for transforming CreateClothingResource to CreateClothingCommand.
/// Transforms from API layer (Resource) to Domain layer (Command).
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public static class CreateClothingCommandFromResourceAssembler
{
    /// <summary>
    /// Transforms a CreateClothingResource to a CreateClothingCommand.
    /// </summary>
    /// <param name="resource">The resource to transform.</param>
    /// <returns>The command created from the resource.</returns>
    public static CreateClothingCommand ToCommandFromResource(
        CreateClothingResource resource)
    {
        return new CreateClothingCommand(
            resource.Name,
            resource.CategoryId,
            resource.Price,
            resource.Stock,
            resource.Size,
            resource.Color,
            resource.ClothingState);
    }
}

