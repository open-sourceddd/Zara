using Zara.Clothing.Domain.Model.Aggregates;
using Zara.Clothing.Domain.Model.Commands;
using Zara.Clothing.Domain.Repositories;
using Zara.Clothing.Domain.Services;
using Zara.Shared.Domain.Repositories;
using ClothingAggregate = Zara.Clothing.Domain.Model.Aggregates.Clothing;

namespace Zara.Clothing.Application.Internal.CommandServices;

/// <summary>
/// Application service for handling clothing commands.
/// Orchestrates domain logic and persistence operations.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public class ClothingCommandService(
    IClothingRepository repository,
    IUnitOfWork unitOfWork) : IClothingCommandService
{
    /// <summary>
    /// Handles the creation of a new clothing item.
    /// Validates business rules including uniqueness of name within category.
    /// </summary>
    /// <param name="command">The command containing clothing data.</param>
    /// <returns>The created clothing item, or null if creation failed.</returns>
    public async Task<ClothingAggregate?> Handle(CreateClothingCommand command)
    {
        try
        {
            // Business rule: No two clothing items with the same name in the same category
            var existingClothing = await repository.FindByNameAndCategoryIdAsync(command.Name, command.CategoryId);
            if (existingClothing != null)
            {
                throw new InvalidOperationException($"A clothing item with the name '{command.Name}' already exists in category {command.CategoryId}.");
            }

            // Create the entity using the constructor with Command
            // This validates all business rules automatically
            var clothing = new ClothingAggregate(command);

            // Add to repository
            await repository.AddAsync(clothing);

            // Save changes to the database
            await unitOfWork.CompleteAsync();

            // Return the created entity
            return clothing;
        }
        catch (InvalidOperationException)
        {
            // Re-throw business rule violations
            throw;
        }
        catch (ArgumentException)
        {
            // Re-throw validation errors
            throw;
        }
        catch (Exception ex)
        {
            // Log the error (in production use ILogger)
            Console.WriteLine($"Error creating clothing item: {ex.Message}");
            return null;
        }
    }
}

