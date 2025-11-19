using Zara.Clothing.Domain.Model.Aggregates;
using Zara.Shared.Domain.Repositories;
using ClothingAggregate = Zara.Clothing.Domain.Model.Aggregates.Clothing;

namespace Zara.Clothing.Domain.Repositories;

/// <summary>
/// Repository interface for Clothing aggregate.
/// Extends IBaseRepository to inherit common CRUD operations.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public interface IClothingRepository : IBaseRepository<ClothingAggregate>
{
    /// <summary>
    /// Finds a clothing item by name and category identifier asynchronously.
    /// Used to validate business rule: no two clothing items with the same name in the same category.
    /// </summary>
    /// <param name="name">The clothing name.</param>
    /// <param name="categoryId">The category identifier.</param>
    /// <returns>The clothing item if found, otherwise null.</returns>
    Task<ClothingAggregate?> FindByNameAndCategoryIdAsync(string name, int categoryId);
}

