using System.Net.Mime;
using Zara.Clothing.Domain.Services;
using Zara.Clothing.Interfaces.REST.Resources;
using Zara.Clothing.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Zara.Clothing.Interfaces.REST;

/// <summary>
/// Controller for managing clothing items.
/// Handles HTTP requests and coordinates with application services.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
[ApiController]
[Route("api/v1/clothing")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Clothing")]
public class ClothingController(
    IClothingCommandService commandService)
    : ControllerBase
{
    /// <summary>
    /// Creates a new clothing item.
    /// </summary>
    /// <param name="resource">The clothing item data.</param>
    /// <returns>The created clothing item with generated ClothingId.</returns>
    /// <response code="201">Returns the newly created clothing item.</response>
    /// <response code="400">If the input data is invalid or business rules are violated.</response>
    /// <response code="500">If an internal server error occurs.</response>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create Clothing Item",
        Description = "Creates a new clothing item. Validates business rules including: name uniqueness within category, price must be greater than zero, stock must be non-negative, valid size and clothing state values.",
        OperationId = "CreateClothing")]
    [SwaggerResponse(201, "Clothing item created successfully.", typeof(ClothingResource))]
    [SwaggerResponse(400, "Invalid input data or business rule violation.")]
    [SwaggerResponse(500, "Internal server error.")]
    public async Task<IActionResult> CreateClothing(
        [FromBody] CreateClothingResource resource)
    {
        try
        {
            // 1. Transform Resource to Command
            var command = CreateClothingCommandFromResourceAssembler
                .ToCommandFromResource(resource);

            // 2. Execute the command through the service
            var result = await commandService.Handle(command);

            // 3. Verify if creation was successful
            if (result is null)
                return StatusCode(500, new { message = "An error occurred while creating the clothing item." });

            // 4. Transform Entity to Resource for the response
            var clothingResource = ClothingResourceFromEntityAssembler
                .ToResourceFromEntity(result);

            // 5. Return 201 Created with the resource in the body
            return StatusCode(201, clothingResource);
        }
        catch (ArgumentException ex)
        {
            // Validation errors (business rules)
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Business rule violations (e.g., duplicate name in category)
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception)
        {
            // Unexpected errors
            return StatusCode(500, new { message = "An error occurred while processing the request." });
        }
    }
}

