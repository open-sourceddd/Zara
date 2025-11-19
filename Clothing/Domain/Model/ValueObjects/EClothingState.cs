namespace Zara.Clothing.Domain.Model.ValueObjects;

/// <summary>
/// Enumeration representing the possible state values for clothing items.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public enum EClothingState
{
    /// <summary>
    /// Inactive state - clothing item is not available.
    /// </summary>
    Inactive = 0,
    
    /// <summary>
    /// Active state - clothing item is available for sale.
    /// </summary>
    Active = 1,
    
    /// <summary>
    /// Discontinued state - clothing item is no longer produced.
    /// </summary>
    Discontinued = 2
}

