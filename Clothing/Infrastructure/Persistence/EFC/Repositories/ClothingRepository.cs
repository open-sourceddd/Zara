using Zara.Clothing.Domain.Model.Aggregates;
using Zara.Clothing.Domain.Repositories;
using Zara.Shared.Infrastructure.Persistence.EFC.Configuration;
using Zara.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;
using ClothingAggregate = Zara.Clothing.Domain.Model.Aggregates.Clothing;

namespace Zara.Clothing.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Entity Framework Core implementation of IClothingRepository.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public class ClothingRepository(AppDbContext context) 
    : BaseRepository<ClothingAggregate>(context), 
      IClothingRepository
{
    /// <inheritdoc />
    public async Task<ClothingAggregate?> FindByNameAndCategoryIdAsync(string name, int categoryId)
    {
        return await Context.Set<ClothingAggregate>()
            .FirstOrDefaultAsync(c => c.Name == name && c.CategoryId == categoryId);
    }
}

