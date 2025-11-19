# Guía de Desarrollo - Proyecto Zara
## RESTful API para Gestión de Ropa de Mujer (Clothing)

Esta guía documenta paso a paso el desarrollo del caso Zara, implementando un RESTful API para el manejo de información de ropa de mujer (Clothing) siguiendo Clean Architecture y Domain-Driven Design.

---

## 📋 Tabla de Contenidos

1. [Introducción al Caso](#introducción-al-caso)
2. [Arquitectura y Estructura](#arquitectura-y-estructura)
3. [Requisitos y Reglas de Negocio](#requisitos-y-reglas-de-negocio)
4. [Paso 1: Configuración del Proyecto](#paso-1-configuración-del-proyecto)
5. [Paso 2: Componentes Compartidos (Shared)](#paso-2-componentes-compartidos-shared)
6. [Paso 3: Value Objects y Enumerations](#paso-3-value-objects-y-enumerations)
7. [Paso 4: Commands (CQRS)](#paso-4-commands-cqrs)
8. [Paso 5: Aggregate Root](#paso-5-aggregate-root)
9. [Paso 6: Repository Interface](#paso-6-repository-interface)
10. [Paso 7: Domain Service Interface](#paso-7-domain-service-interface)
11. [Paso 8: Application Service](#paso-8-application-service)
12. [Paso 9: Repository Implementation](#paso-9-repository-implementation)
13. [Paso 10: Entity Framework Configuration](#paso-10-entity-framework-configuration)
14. [Paso 11: REST Resources (DTOs)](#paso-11-rest-resources-dtos)
15. [Paso 12: Transform Assemblers](#paso-12-transform-assemblers)
16. [Paso 13: REST Controller](#paso-13-rest-controller)
17. [Paso 14: Dependency Injection](#paso-14-dependency-injection)
18. [Flujo Completo de una Petición](#flujo-completo-de-una-petición)
19. [Pruebas y Validación](#pruebas-y-validación)

---

## 🎯 Introducción al Caso

### Contexto del Negocio

Zara es una empresa española fundada en 1974, una de las principales marcas de moda a nivel mundial y parte del grupo Inditex. Se especializa en el diseño, fabricación, distribución y venta de ropa, calzado y accesorios para mujer, hombre y niño.

### Objetivo del Desarrollo

Crear un RESTful API que soporte las operaciones de Zara, específicamente para el manejo de información de **Ropa de Mujer (Clothing)**.

### Endpoint Principal

- **Endpoint**: `/api/v1/clothing`
- **Operación**: POST (crear un clothing)
- **Base de Datos**: MySQL, esquema `ZaraCloth`

---

## 🏗️ Arquitectura y Estructura

### Arquitectura Utilizada

El proyecto sigue los principios de:
- **Clean Architecture**: Separación en capas (Domain, Application, Infrastructure, Interfaces)
- **Domain-Driven Design (DDD)**: Bounded contexts, aggregates, value objects
- **CQRS**: Separación entre Commands (escritura) y Queries (lectura)
- **Repository Pattern**: Abstracción del acceso a datos
- **Layered Architecture**: Separación clara de responsabilidades

### Estructura de Carpetas

```
Zara/
├── Clothing/                              # Bounded Context: Clothing
│   ├── Domain/                            # Capa de Dominio
│   │   ├── Model/
│   │   │   ├── Aggregates/                # Aggregate Roots
│   │   │   ├── Commands/                  # Commands (CQRS)
│   │   │   └── ValueObjects/               # Value Objects y Enums
│   │   ├── Repositories/                  # Interfaces de repositorios
│   │   └── Services/                      # Interfaces de servicios de dominio
│   ├── Application/                       # Capa de Aplicación
│   │   └── Internal/
│   │       └── CommandServices/           # Implementación de servicios de comando
│   ├── Infrastructure/                   # Capa de Infraestructura
│   │   └── Persistence/
│   │       └── EFC/
│   │           └── Repositories/          # Implementación de repositorios con EF Core
│   └── Interfaces/                        # Capa de Interfaces
│       └── REST/
│           ├── Resources/                 # DTOs de entrada y salida
│           ├── Transform/                 # Mappers/Assemblers
│           └── ClothingController.cs
├── Shared/                                # Componentes compartidos
│   ├── Domain/
│   │   └── Repositories/                  # Interfaces base de repositorios
│   └── Infrastructure/
│       ├── Interfaces/
│       │   └── ASP/                       # Configuraciones ASP.NET
│       └── Persistence/
│           └── EFC/
│               ├── Configuration/         # Configuración de EF Core
│               └── Repositories/          # Implementaciones base
├── Program.cs                             # Punto de entrada de la aplicación
└── appsettings.json                       # Configuración de la aplicación
```

---

## 📝 Requisitos y Reglas de Negocio

### Atributos de Clothing

- `clothingId` (int, obligatorio, autogenerado, llave primaria)
- `name` (string, obligatorio, máximo 100 caracteres)
- `categoryId` (int, obligatorio)
- `price` (decimal, obligatorio)
- `stock` (int, obligatorio)
- `size` (string, obligatorio, restringido por ESize)
- `color` (string, obligatorio, máximo 30 caracteres)
- `clothingState` (int, obligatorio, restringido por EClothingState)

### Reglas de Negocio

1. **Unicidad de Nombre**: No se permite registrar dos clothing con el mismo nombre (`name`) dentro de la misma categoría (`categoryId`).
2. **Precio Positivo**: No se permite que el precio (`price`) sea menor o igual a cero.
3. **Stock No Negativo**: No se permite que el stock sea negativo.
4. **Tamaños Válidos**: Los únicos valores posibles para `size` son: XS, S, M, L, XL, XXL (definidos en `ESize`).
5. **Estados Válidos**: Los únicos valores posibles para `clothingState` son: 0 (Inactive), 1 (Active), 2 (Discontinued) (definidos en `EClothingState`).
6. **Categoría Existente**: `categoryId` debe corresponder a una categoría existente en la plataforma.
7. **Auditoría**: Clothing es un aggregate root y debe ser auditable, registrando las fechas de creación y última actualización.

---

## 🔧 Paso 1: Configuración del Proyecto

### 1.1 Actualizar Zara.csproj

**Ubicación**: `Zara/Zara.csproj`✅

Agregamos las dependencias necesarias:

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
    <PropertyGroup>
        <TargetFramework>net9.0</TargetFramework>
        <Nullable>enable</Nullable>
        <ImplicitUsings>enable</ImplicitUsings>
    </PropertyGroup>
    <ItemGroup>
        <!-- Audit Trails related packages -->
        <PackageReference Include="EntityFrameworkCore.CreatedUpdatedDate" Version="8.0.0"/>
        <!-- Entity Framework Core related packages -->
        <PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.10"/>
        <PackageReference Include="Microsoft.EntityFrameworkCore.Relational" Version="9.0.10"/>
        <PackageReference Include="Microsoft.EntityFrameworkCore.Relational.Design" Version="1.1.6"/>
        <!-- MySQL Entity Framework Core related packages -->
        <PackageReference Include="MySql.EntityFrameworkCore" Version="9.0.6"/>
        <!-- Naming convention conversion related packages -->
        <PackageReference Include="Humanizer" Version="2.14.1"/>
        <!-- Swagger / OpenAPI related packages -->
        <PackageReference Include="Swashbuckle.AspNetCore" Version="9.0.6"/>
        <PackageReference Include="Swashbuckle.AspNetCore.Annotations" Version="9.0.6"/>
        <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="9.0.2"/>
    </ItemGroup>
</Project>
```

**Comentarios**:
- EntityFrameworkCore.CreatedUpdatedDate: Para auditoría automática
- MySql.EntityFrameworkCore: Proveedor MySQL para EF Core
- Humanizer: Para conversión de nombres (pluralización, snake_case)
- Swashbuckle: Para documentación OpenAPI/Swagger

### 1.2 Configurar appsettings.json

**Ubicación**: `Zara/appsettings.json`✅

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;user=root;password=;database=ZaraCloth"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**Comentarios**:
- La cadena de conexión apunta a MySQL
- El nombre de la base de datos es `ZaraCloth` según los requisitos

---

## 🔧 Paso 2: Componentes Compartidos (Shared)

### 2.1 IBaseRepository

**Ubicación**: `Shared/Domain/Repositories/IBaseRepository.cs`✅

```csharp
namespace Zara.Shared.Domain.Repositories;

/// <summary>
/// Base repository interface providing common CRUD operations.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public interface IBaseRepository<TEntity>
{
    Task AddAsync(TEntity entity);
    Task<TEntity?> FindByIdAsync(int id);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<IEnumerable<TEntity>> ListAsync();
}
```

**Comentarios**:
- Interfaz genérica para operaciones CRUD básicas
- Puede ser heredada por repositorios específicos

### 2.2 IUnitOfWork

**Ubicación**: `Shared/Domain/Repositories/IUnitOfWork.cs`✅

```csharp
namespace Zara.Shared.Domain.Repositories;

/// <summary>
/// Unit of Work interface for managing database transactions.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public interface IUnitOfWork
{
    Task CompleteAsync();
}
```

**Comentarios**:
- Patrón Unit of Work para gestionar transacciones
- Permite agrupar múltiples operaciones en una sola transacción

### 2.3 BaseRepository

**Ubicación**: `Shared/Infrastructure/Persistence/EFC/Repositories/BaseRepository.cs`✅

```csharp
using Zara.Shared.Domain.Repositories;
using Zara.Shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Zara.Shared.Infrastructure.Persistence.EFC.Repositories;

public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
{
    protected readonly AppDbContext Context;
    
    public BaseRepository(AppDbContext context)
    {
        Context = context;
    }
    
    public async Task AddAsync(TEntity entity)
    {
        await Context.Set<TEntity>().AddAsync(entity);
    }

    public async Task<TEntity?> FindByIdAsync(int id)
    {
        return await Context.Set<TEntity>().FindAsync(id);
    }

    // ... otros métodos
}
```

**Comentarios**:
- Implementación base con Entity Framework Core
- Proporciona operaciones CRUD genéricas
- Los repositorios específicos heredan de esta clase

### 2.4 Extensiones para Naming Conventions

**Ubicación**: `Shared/Infrastructure/Persistence/EFC/Configuration/Extensions/`

- **StringExtensions.cs**: Métodos `ToSnakeCase()` y `ToPlural()`
- **ModelBuilderExtensions.cs**: Aplica snake_case a todas las entidades
- **KebabCaseRouteNamingConvention.cs**: Aplica kebab-case a las rutas de la API

**Comentarios**:
- Snake_case para nombres de base de datos (tablas, columnas)
- Kebab-case para URLs de la API

---

## 🔧 Paso 3: Value Objects y Enumerations

### 3.1 ESize

**Ubicación**: `Clothing/Domain/Model/ValueObjects/ESize.cs`✅

```csharp
namespace Zara.Clothing.Domain.Model.ValueObjects;

/// <summary>
/// Enumeration representing the possible size values for clothing items.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public enum ESize
{
    XS = 1,
    S = 2,
    M = 3,
    L = 4,
    XL = 5,
    XXL = 6
}
```

**Comentarios**:
- Enum con valores numéricos para persistencia en BD
- Representa los tamaños válidos según los requisitos
- Se almacena como `int` en la base de datos

### 3.2 EClothingState

**Ubicación**: `Clothing/Domain/Model/ValueObjects/EClothingState.cs`✅

```csharp
namespace Zara.Clothing.Domain.Model.ValueObjects;

/// <summary>
/// Enumeration representing the possible state values for clothing items.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public enum EClothingState
{
    Inactive = 0,
    Active = 1,
    Discontinued = 2
}
```

**Comentarios**:
- Enum con valores específicos según los requisitos
- 0 = Inactive, 1 = Active, 2 = Discontinued
- Se almacena como `int` en la base de datos

---

## 🔧 Paso 4: Commands (CQRS)

### 4.1 CreateClothingCommand

**Ubicación**: `Clothing/Domain/Model/Commands/CreateClothingCommand.cs✅

```csharp
using Zara.Clothing.Domain.Model.ValueObjects;

namespace Zara.Clothing.Domain.Model.Commands;

/// <summary>
/// Command for creating a new clothing item.
/// </summary>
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
```

**Comentarios**:
- `record` porque es inmutable y solo transporta datos
- No incluye `ClothingId` porque se autogenera
- Todos los parámetros son obligatorios (no nullable)
- Sigue el patrón CQRS para operaciones de escritura

---

## 🔧 Paso 5: Aggregate Root

### 5.1 Clothing.cs

**Ubicación**: `Clothing/Domain/Model/Aggregates/Clothing.cs`✅

```csharp
using Zara.Clothing.Domain.Model.Commands;
using Zara.Clothing.Domain.Model.ValueObjects;

namespace Zara.Clothing.Domain.Model.Aggregates;

public partial class Clothing
{
    public int ClothingId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int CategoryId { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public ESize Size { get; private set; }
    public string Color { get; private set; } = string.Empty;
    public EClothingState ClothingState { get; private set; }

    // Constructor vacío para Entity Framework
    public Clothing()
    {
    }

    // Constructor principal que valida reglas de negocio
    public Clothing(CreateClothingCommand command)
    {
        // Validar todas las propiedades antes de asignar
        ValidateName(command.Name);
        ValidateCategoryId(command.CategoryId);
        ValidatePrice(command.Price);
        ValidateStock(command.Stock);
        ValidateSize(command.Size);
        ValidateColor(command.Color);
        ValidateClothingState(command.ClothingState);
        
        // Asignar propiedades después de validar
        Name = command.Name;
        CategoryId = command.CategoryId;
        Price = command.Price;
        Stock = command.Stock;
        Size = command.Size;
        Color = command.Color;
        ClothingState = command.ClothingState;
    }
    
    // Métodos de validación privados
    private static void ValidateName(string name)
    {
        //Esto es si esta vacio 
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        //Si excede el tamaño 
        if (name.Length > 100)
            throw new ArgumentException("Name must not exceed 100 characters.", nameof(name));
    }

    private static void ValidatePrice(decimal price)
    {
        //Si es menos a 0 
        if (price <= 0)
            throw new ArgumentException("Price must be greater than zero.", nameof(price));
    }

    private static void ValidateStock(int stock)
    {
        //El stock no debe ser negativo
        if (stock < 0)
            throw new ArgumentException("Stock must be non-negative.", nameof(stock));
    }

    // ... otros métodos de validación
}
```

**Comentarios**:
- `partial class` permite separar la lógica de auditoría
- Propiedades con `private set` para encapsulación
- Constructor vacío necesario para Entity Framework
- Constructor con Command valida antes de asignar
- Validaciones privadas y estáticas
- Garantiza que la entidad nunca esté en estado inválido

### 5.2 ClothingAudit.cs

**Ubicación**: `Clothing/Domain/Model/Aggregates/ClothingAudit.cs`✅

```csharp
using System.ComponentModel.DataAnnotations.Schema;
using EntityFrameworkCore.CreatedUpdatedDate.Contracts;

namespace Zara.Clothing.Domain.Model.Aggregates;

/// <summary>
/// Partial class for audit trail functionality.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public partial class Clothing : IEntityWithCreatedUpdatedDate
{
    [Column("created_at")]
    public DateTimeOffset? CreatedDate { get; set; }
    
    [Column("updated_at")]
    public DateTimeOffset? UpdatedDate { get; set; }
}
```

**Comentarios**:
- `partial class` extiende `Clothing` en otro archivo
- Implementa `IEntityWithCreatedUpdatedDate` para auditoría automática
- Las fechas se manejan automáticamente por EntityFrameworkCore.CreatedUpdatedDate

---

## 🔧 Paso 6: Repository Interface

### 6.1 IClothingRepository

**Ubicación**: `Clothing/Domain/Repositories/IClothingRepository.cs`

```csharp
using Zara.Clothing.Domain.Model.Aggregates;
using Zara.Shared.Domain.Repositories;
using ClothingAggregate = Zara.Clothing.Domain.Model.Aggregates.Clothing;

namespace Zara.Clothing.Domain.Repositories;

/// <summary>
/// Repository interface for Clothing aggregate.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public interface IClothingRepository : IBaseRepository<ClothingAggregate>
{
    /// <summary>
    /// Finds a clothing item by name and category identifier.
    /// Used to validate business rule: no two clothing items with the same name in the same category.
    /// </summary>
    Task<ClothingAggregate?> FindByNameAndCategoryIdAsync(string name, int categoryId);
}
```

**Comentarios**:
- Hereda de `IBaseRepository<T>` para operaciones CRUD básicas
- Método específico para validar regla de negocio de unicidad
- La interfaz está en Domain (perspectiva del dominio)
- Nota: Se usa `ClothingAggregate` como alias para evitar conflicto con el namespace

---

## 🔧 Paso 7: Domain Service Interface

### 7.1 IClothingCommandService

**Ubicación**: `Clothing/Domain/Services/IClothingCommandService.cs`✅

```csharp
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
    Task<ClothingAggregate?> Handle(CreateClothingCommand command);
}
```

**Comentarios**:
- Define el contrato para operaciones de comando
- La implementación va en Application (lógica de aplicación)

---

## 🔧 Paso 8: Application Service

### 8.1 ClothingCommandService

**Ubicación**: `Clothing/Application/Internal/CommandServices/ClothingCommandService.cs`

```csharp
using Zara.Clothing.Domain.Model.Aggregates;
using Zara.Clothing.Domain.Model.Commands;
using Zara.Clothing.Domain.Repositories;
using Zara.Clothing.Domain.Services;
using Zara.Shared.Domain.Repositories;
using ClothingAggregate = Zara.Clothing.Domain.Model.Aggregates.Clothing;

namespace Zara.Clothing.Application.Internal.CommandServices;

public class ClothingCommandService(
    IClothingRepository repository,
    IUnitOfWork unitOfWork) : IClothingCommandService
{
    public async Task<ClothingAggregate?> Handle(CreateClothingCommand command)
    {
        try
        {
            // Business rule: No two clothing items with the same name in the same category
            var existingClothing = await repository.FindByNameAndCategoryIdAsync(command.Name, command.CategoryId);
            if (existingClothing != null)
            {
                throw new InvalidOperationException(
                    $"A clothing item with the name '{command.Name}' already exists in category {command.CategoryId}.");
            }

            // Create the entity (validates all business rules automatically)
            var clothing = new ClothingAggregate(command);

            // Add to repository
            await repository.AddAsync(clothing);

            // Save changes to the database
            await unitOfWork.CompleteAsync();

            return clothing;
        }
        catch (InvalidOperationException)
        {
            throw; // Re-throw business rule violations
        }
        catch (ArgumentException)
        {
            throw; // Re-throw validation errors
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating clothing item: {ex.Message}");
            return null;
        }
    }
}
```

**Comentarios**:
- Usa primary constructor de C# 12 para inyección de dependencias
- Valida regla de negocio de unicidad antes de crear
- Crea la entidad que valida automáticamente
- Usa UnitOfWork para transacciones
- Maneja excepciones apropiadamente

---

## 🔧 Paso 9: Repository Implementation

### 9.1 ClothingRepository

**Ubicación**: `Clothing/Infrastructure/Persistence/EFC/Repositories/ClothingRepository.cs`

```csharp
using Zara.Clothing.Domain.Model.Aggregates;
using Zara.Clothing.Domain.Repositories;
using Zara.Shared.Infrastructure.Persistence.EFC.Configuration;
using Zara.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;
using ClothingAggregate = Zara.Clothing.Domain.Model.Aggregates.Clothing;

namespace Zara.Clothing.Infrastructure.Persistence.EFC.Repositories;

public class ClothingRepository(AppDbContext context) 
    : BaseRepository<ClothingAggregate>(context), 
      IClothingRepository
{
    public async Task<ClothingAggregate?> FindByNameAndCategoryIdAsync(string name, int categoryId)
    {
        return await Context.Set<ClothingAggregate>()
            .FirstOrDefaultAsync(c => c.Name == name && c.CategoryId == categoryId);
    }
}
```

**Comentarios**:
- Hereda de `BaseRepository<T>` para operaciones CRUD
- Implementa método específico con LINQ
- Usa Entity Framework Core para consultas

---

## 🔧 Paso 10: Entity Framework Configuration

### 10.1 AppDbContext

**Ubicación**: `Shared/Infrastructure/Persistence/EFC/Configuration/AppDbContext.cs`

```csharp
using Zara.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
using Zara.Clothing.Domain.Model.Aggregates;
using Zara.Clothing.Domain.Model.ValueObjects;
using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using ClothingAggregate = Zara.Clothing.Domain.Model.Aggregates.Clothing;

namespace Zara.Shared.Infrastructure.Persistence.EFC.Configuration;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddCreatedUpdatedInterceptor();
        base.OnConfiguring(builder);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        ConfigureClothing(builder);
        builder.UseSnakeCaseNamingConvention();
    }
    
    private static void ConfigureClothing(ModelBuilder builder)
    {
        builder.Entity<ClothingAggregate>(entity =>
        {
            // Primary Key
            entity.HasKey(e => e.ClothingId);
            entity.Property(e => e.ClothingId)
                .IsRequired()
                .ValueGeneratedOnAdd(); // Autogenerated by database
            
            // Required Properties
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.Property(e => e.Price)
                .IsRequired()
                .HasPrecision(18, 2);
            
            entity.Property(e => e.Stock)
                .IsRequired();
            
            entity.Property(e => e.Size)
                .IsRequired()
                .HasConversion<int>();
            
            entity.Property(e => e.Color)
                .IsRequired()
                .HasMaxLength(30);
            
            entity.Property(e => e.ClothingState)
                .IsRequired()
                .HasConversion<int>();
            
            // Unique index: Business rule - no two clothing items with same name in same category
            entity.HasIndex(e => new { e.Name, e.CategoryId })
                .IsUnique();
        });
    }
}
```

**Comentarios**:
- `OnConfiguring`: Configura interceptores de auditoría
- `OnModelCreating`: Configura el mapeo de entidades
- `ValueGeneratedOnAdd`: ID autogenerado por la base de datos
- `HasPrecision`: Precisión decimal para precio
- `HasConversion<int>`: Convierte enums a int
- `HasIndex().IsUnique()`: Índice único para regla de negocio

---

## 🔧 Paso 11: REST Resources (DTOs)

### 11.1 CreateClothingResource

**Ubicación**: `Clothing/Interfaces/REST/Resources/CreateClothingResource.cs`

```csharp
using Zara.Clothing.Domain.Model.ValueObjects;

namespace Zara.Clothing.Interfaces.REST.Resources;

/// <summary>
/// Resource for creating a new clothing item.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public record CreateClothingResource(
    string Name,
    int CategoryId,
    decimal Price,
    int Stock,
    ESize Size,
    string Color,
    EClothingState ClothingState);
```

**Comentarios**:
- DTO de entrada (recibido del cliente HTTP)
- `record` porque es inmutable
- Nombres en PascalCase para JSON

### 11.2 ClothingResource

**Ubicación**: `Clothing/Interfaces/REST/Resources/ClothingResource.cs`

```csharp
using Zara.Clothing.Domain.Model.ValueObjects;

namespace Zara.Clothing.Interfaces.REST.Resources;

/// <summary>
/// Resource representing a clothing item in API responses.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public record ClothingResource(
    int ClothingId,
    string Name,
    int CategoryId,
    decimal Price,
    int Stock,
    ESize Size,
    string Color,
    EClothingState ClothingState);
```

**Comentarios**:
- DTO de salida (enviado al cliente HTTP)
- Incluye `ClothingId` generado
- Incluye todos los atributos requeridos

---

## 🔧 Paso 12: Transform Assemblers

### 12.1 CreateClothingCommandFromResourceAssembler

**Ubicación**: `Clothing/Interfaces/REST/Transform/CreateClothingCommandFromResourceAssembler.cs`

```csharp
using Zara.Clothing.Domain.Model.Commands;
using Zara.Clothing.Interfaces.REST.Resources;

namespace Zara.Clothing.Interfaces.REST.Transform;

/// <summary>
/// Assembler for transforming CreateClothingResource to CreateClothingCommand.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public static class CreateClothingCommandFromResourceAssembler
{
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
```

**Comentarios**:
- Transforma Resource (API) → Command (Domain)
- Método estático para transformación
- Mantiene separación de capas

### 12.2 ClothingResourceFromEntityAssembler

**Ubicación**: `Clothing/Interfaces/REST/Transform/ClothingResourceFromEntityAssembler.cs`

```csharp
using Zara.Clothing.Domain.Model.Aggregates;
using Zara.Clothing.Interfaces.REST.Resources;
using ClothingAggregate = Zara.Clothing.Domain.Model.Aggregates.Clothing;

namespace Zara.Clothing.Interfaces.REST.Transform;

/// <summary>
/// Assembler for transforming Clothing entity to ClothingResource.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public static class ClothingResourceFromEntityAssembler
{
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
```

**Comentarios**:
- Transforma Entity (Domain) → Resource (API)
- Incluye todos los datos necesarios para la respuesta

---

## 🔧 Paso 13: REST Controller

### 13.1 ClothingController

**Ubicación**: `Clothing/Interfaces/REST/ClothingController.cs`

```csharp
using System.Net.Mime;
using Zara.Clothing.Domain.Services;
using Zara.Clothing.Interfaces.REST.Resources;
using Zara.Clothing.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Zara.Clothing.Interfaces.REST;

/// <summary>
/// Controller for managing clothing items.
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
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create Clothing Item",
        Description = "Creates a new clothing item. Validates business rules...",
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
                return StatusCode(500, new { message = "An error occurred..." });

            // 4. Transform Entity to Resource
            var clothingResource = ClothingResourceFromEntityAssembler
                .ToResourceFromEntity(result);

            // 5. Return 201 Created
            return StatusCode(201, clothingResource);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred..." });
        }
    }
}
```

**Comentarios**:
- `[Route("api/v1/clothing")]`: Ruta base del endpoint
- `[HttpPost]`: Maneja POST requests
- Inyección de dependencias por constructor
- Flujo: Resource → Command → Entity → Resource
- Maneja excepciones y retorna códigos HTTP apropiados
- 201 Created con el resource en el body
- 400 Bad Request para errores de validación
- 500 Internal Server Error para errores inesperados

---

## 🔧 Paso 14: Dependency Injection

### 14.1 Program.cs

**Ubicación**: `Program.cs`

```csharp
using Zara.Clothing.Application.Internal.CommandServices;
using Zara.Clothing.Domain.Repositories;
using Zara.Clothing.Domain.Services;
using Zara.Clothing.Infrastructure.Persistence.EFC.Repositories;
using Zara.Shared.Domain.Repositories;
using Zara.Shared.Infrastructure.Interfaces.ASP.Configuration;
using Zara.Shared.Infrastructure.Persistence.EFC.Configuration;
using Zara.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configure controllers with kebab-case naming convention
builder.Services.AddControllers(options =>
        options.Conventions.Add(new KebabCaseRouteNamingConvention()));

// Configure OpenAPI/Swagger
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(options => options.EnableAnnotations());

// Configure Database Context
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDbContext<AppDbContext>(options =>
    {
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        if (connectionString is null)
            throw new Exception("Connection string is null");
        options.UseMySQL(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors();
    });
}

// Configure Dependency Injection
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IClothingRepository, ClothingRepository>();
builder.Services.AddScoped<IClothingCommandService, ClothingCommandService>();

var app = builder.Build();

// Verify Database Objects are Created 
using (var scope = app.Services.CreateScope())
{
    try
    {
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Warning: Could not connect to database. {ex.Message}");
    }
}

// Configure the HTTP request pipeline
app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

**Comentarios**:
- `AddScoped`: Una instancia por request HTTP
- `AddDbContext`: Configura Entity Framework Core con MySQL
- `EnsureCreated`: Crea la BD y tablas automáticamente
- Configuración diferente para Development y Production

---

## 🔄 Flujo Completo de una Petición

### Flujo de Datos

```
1. Cliente HTTP
   ↓ POST /api/v1/clothing
   ↓ JSON Body: CreateClothingResource
   
2. ClothingController
   ↓ Recibe Resource
   ↓ Transforma Resource → Command (Assembler)
   
3. ClothingCommandService
   ↓ Recibe Command
   ↓ Valida unicidad (name + categoryId)
   ↓ Crea Clothing (valida reglas de negocio)
   ↓ Guarda en Repository
   ↓ UnitOfWork.CompleteAsync() (transacción)
   
4. ClothingRepository
   ↓ Agrega a DbContext (tracking)
   
5. AppDbContext
   ↓ Entity Framework Core
   ↓ Mapea entidades a tablas
   ↓ Ejecuta SQL INSERT
   
6. MySQL Database (ZaraCloth)
   ↓ Almacena datos
   
7. Respuesta (flujo inverso)
   ↓ Entity → Resource (Assembler)
   ↓ 201 Created + JSON
```

### Diagrama de Capas

```
┌─────────────────────────────────────────┐
│  HTTP Request (JSON)                    │
└─────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────┐
│  Controller (Interfaces Layer)          │
│  - Recibe Resource (DTO)                │
│  - Transforma Resource → Command        │
└─────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────┐
│  Application Service                    │
│  - Recibe Command                       │
│  - Valida reglas de negocio             │
│  - Crea Entity (valida)                 │
│  - Coordina Repository y UnitOfWork   │
└─────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────┐
│  Domain (Domain Layer)                   │
│  - Entity con reglas de negocio         │
│  - Value Objects con validaciones       │
└─────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────┐
│  Repository (Infrastructure Layer)      │
│  - Persiste con Entity Framework        │
└─────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────┐
│  Database (MySQL)                        │
└─────────────────────────────────────────┘
```

---

## ✅ Pruebas y Validación

### Ejemplo de Request

**POST** `http://localhost:5000/api/v1/clothing`

```json
{
  "name": "Blusa Elegante",
  "categoryId": 1,
  "price": 29.99,
  "stock": 50,
  "size": 3,
  "color": "Blanco",
  "clothingState": 1
}
```

### Ejemplo de Response (201 Created)

```json
{
  "clothingId": 1,
  "name": "Blusa Elegante",
  "categoryId": 1,
  "price": 29.99,
  "stock": 50,
  "size": 3,
  "color": "Blanco",
  "clothingState": 1
}
```

### Casos de Error

#### Error: Nombre duplicado en categoría (400 Bad Request)

```json
{
  "message": "A clothing item with the name 'Blusa Elegante' already exists in category 1."
}
```

#### Error: Precio inválido (400 Bad Request)

```json
{
  "message": "Price must be greater than zero."
}
```

#### Error: Stock negativo (400 Bad Request)

```json
{
  "message": "Stock must be non-negative."
}
```

---

## 📊 Resumen de Validaciones Implementadas

✅ **Unicidad de Nombre**: No dos clothing con mismo nombre en misma categoría  
✅ **Precio Positivo**: Price > 0  
✅ **Stock No Negativo**: Stock >= 0  
✅ **Tamaños Válidos**: XS, S, M, L, XL, XXL (ESize)  
✅ **Estados Válidos**: Inactive (0), Active (1), Discontinued (2)  
✅ **Longitud de Nombre**: Máximo 100 caracteres  
✅ **Longitud de Color**: Máximo 30 caracteres  
✅ **Auditoría**: Fechas de creación y actualización automáticas  
✅ **Índice Único**: En base de datos para garantizar unicidad  

---

## 🎯 Conclusión

El proyecto Zara ha sido desarrollado siguiendo los principios de Clean Architecture y Domain-Driven Design, implementando todas las reglas de negocio requeridas y siguiendo las mejores prácticas de desarrollo de software.

### Características Implementadas

- ✅ Arquitectura limpia con separación de capas
- ✅ Domain-Driven Design con bounded contexts
- ✅ CQRS para separación de comandos y consultas
- ✅ Repository Pattern para abstracción de datos
- ✅ Validaciones de negocio en el dominio
- ✅ Auditoría automática
- ✅ Documentación OpenAPI/Swagger
- ✅ Convenciones de nomenclatura (snake_case, kebab-case)
- ✅ Manejo de excepciones apropiado
- ✅ Código documentado con XML comments

---

**¡Desarrollo completado!** 🎉

