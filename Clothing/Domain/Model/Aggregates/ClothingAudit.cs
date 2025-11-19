using System.ComponentModel.DataAnnotations.Schema;
using EntityFrameworkCore.CreatedUpdatedDate.Contracts;

namespace Zara.Clothing.Domain.Model.Aggregates;

/// <summary>
/// Partial class for audit trail functionality.
/// Implements IEntityWithCreatedUpdatedDate for automatic date tracking.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public partial class Clothing : IEntityWithCreatedUpdatedDate
{
    /// <summary>
    /// Gets or sets the creation date.
    /// </summary>
    [Column("created_at")]
    public DateTimeOffset? CreatedDate { get; set; }
    
    /// <summary>
    /// Gets or sets the last update date.
    /// </summary>
    [Column("updated_at")]
    public DateTimeOffset? UpdatedDate { get; set; }
}

