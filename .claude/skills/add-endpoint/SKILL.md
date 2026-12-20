---
name: add-endpoint
description: Add a new REST API endpoint to this ASP.NET Core store API across all layers (Repository, Service, DTOs, AutoMapping, Controller, DI) using async/await. Use when the user asks to add, create or write an endpoint, route, or API action.
argument-hint: "<HTTP verb> <resource> [description]"
---

# Add a REST endpoint

Request: $ARGUMENTS

Every endpoint is RESTful, async from controller to database, and follows `CLAUDE.md` and `.claude/rules/clean-code.md`.

## 1. Gather input

From the request above, or by asking the user, find out:
- HTTP verb and route (e.g. `GET api/products/{id}`)
- Entity / resource (an existing class in `Entities/`)
- Request fields and response fields

Read the existing files for that entity first (controller, service, repository, DTOs, `AutoMapping.cs`) and extend them instead of creating duplicates.

## 2. REST rules

- Controller route: `[Route("api/[controller]")]` with `[ApiController]`. Controller name is the plural resource (`ProductsController`).
- URLs are nouns, never verbs: `GET api/products/5`, not `api/products/getById/5`.
- Use route constraints: `{id:int}`. Bodies come from `[FromBody]` DTOs.
- Verb → result:

| Verb | Route | Success | Failure |
|---|---|---|---|
| `GET` | `api/products` | `Ok(list)` 200 | — |
| `GET` | `api/products/{id:int}` | `Ok(dto)` 200 | `NotFound(message)` 404 |
| `POST` | `api/products` | `CreatedAtAction(nameof(GetProductById), new { id = dto.productId }, dto)` 201 | `BadRequest` 400 / `Conflict` 409 |
| `PUT` | `api/products/{id:int}` | `Ok(dto)` 200 | `NotFound` 404 / `BadRequest` 400 |
| `DELETE` | `api/products/{id:int}` | `NoContent()` 204 | `NotFound` 404 |

- Add `[ProducesResponseType(StatusCodes.Status...)]` for each status the action returns.
- Never return entities or stack traces to the client; only DTOs and clear messages.

## 3. Async rules

- Every method in every layer is `async` and returns `Task` / `Task<T>`.
- Method names do **not** end with `Async`: `GetProductById`, `AddProduct`, `UpdateProduct`, `DeleteProduct`.
- Controller action names describe the operation the same way (`GetProductById`, not `Get`).
- Repositories use only EF Core async APIs: `FindAsync`, `FirstOrDefaultAsync`, `ToListAsync`, `AnyAsync`, `SaveChangesAsync`.
- Never use `SaveChanges()`, `.Result`, `.Wait()` or `async void`.
- `await` all the way up. Return `Task<T?>` when the item may not exist; the controller turns `null` into `NotFound`.

## 4. Layer by layer

Use the same names in every layer. Example for `Product`:

### 4.1 Repository — `Repository/IProductRepository.cs`, `Repository/ProductRepository.cs`

```csharp
public interface IProductRepository
{
    Task<Product?> GetProductById(int id);
}

public class ProductRepository : IProductRepository
{
    private readonly MyStorContext _dbContext;

    public ProductRepository(MyStorContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Product?> GetProductById(int id)
    {
        return await _dbContext.Products.FindAsync(id);
    }
}
```

### 4.2 Service — `Service/IProductService.cs`, `Service/ProductService.cs`

Business rules and validation live here, not in the controller or repository.

```csharp
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Product?> GetProductById(int id)
    {
        return await _productRepository.GetProductById(id);
    }
}
```

### 4.3 DTOs — `DTOs/<Name>DTOs.cs`

Positional records, camelCase parameters, names `<Name>DTORequest` / `<Name>DTOResponse`, DataAnnotations for validation. If the DTO already exists, reuse it. (The example leaves out some fields to stay short.)

```csharp
public record ProductDTORequest([Required] string productName, [Range(0, double.MaxValue)] decimal price, int categoryId);
public record ProductDTOResponse(int productId, string productName, decimal price, int categoryId);
```

### 4.4 Mapping — `API_hm_3/AutoMapping.cs`

Add a `CreateMap` for every new DTO, next to the other maps of the same entity.

```csharp
CreateMap<Product, ProductDTOResponse>();
CreateMap<ProductDTORequest, Product>();
```

### 4.5 Controller — `API_hm_3/Controllers/<Names>Controller.cs`

Inject `I<Name>Service`, `IMapper` and `ILogger<T>` into `private readonly` fields. Take and return DTOs only. Use guard clauses.

```csharp
[HttpGet("{id:int}")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<ActionResult<ProductDTOResponse>> GetProductById(int id)
{
    Product? product = await _productService.GetProductById(id);
    if (product == null)
        return NotFound(ProductNotFoundMessage);

    return Ok(_mapper.Map<ProductDTOResponse>(product));
}
```

Messages are named constants (`private const string ProductNotFoundMessage = "...";`), not inline strings.

### 4.6 DI — `API_hm_3/Program.cs`

Only for a new entity, register next to the other registrations:

```csharp
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
```

## 5. Clean code checklist

Before finishing, check the new code against `.claude/rules/clean-code.md`:
- No magic numbers or strings; use named constants or `appsettings.json`.
- No empty `catch`; catch only specific exceptions, log them with `ILogger<T>`, return a clear status.
- No dead code, commented-out code, unused `using` lines or template comments.
- Injected fields are `private readonly`.
- Fix these issues in files you touch, but don't refactor unrelated files.

## 6. Verify

1. `dotnet build API_hm_3.slnx` must succeed with no new warnings.
2. Add a sample request for the new endpoint to `API_hm_3/API_hm_3.http`.
3. Tell the user how to try it: `dotnet run --project API_hm_3`, then `/swagger` (http://localhost:5212/swagger).
