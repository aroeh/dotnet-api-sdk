# Models and Interfaces
The API SDK provides several models and interfaces which offer common functionality that your application may need or want to use out of the box or to extend.  This section will briefly cover the models and interfaces available.


## ApiControllerBase
The `ApiControllerBase` is a base controller class that centralizes common controller tags as well as a logger.  The base controller specifies support request and content types of `application/json`

Usage:

```csharp
using Dotnet.API.SDK.Controllers;

public class MyApiController
(
    ILogger<MyApiController> logger
) : ApiControllerBase<MyApiController>(logger)
{
    // ... API endpoints and actions
}
```


## PaginationQueryParameters
The `PaginationQueryParameters` model is provided on the API SDK to provide a common model for accepting common pagination requests.  Page and PageSize are optional.  This class is generally intended to be used with incoming requests on API models.

Usage:
```csharp
using Dotnet.API.SDK.Models;
using Microsoft.AspNetCore.Mvc;

namespace MyAppNamespace;

public record MyDataQueryParameters : PaginationQueryParameters
{
    [FromQuery(Name = "myDataProperty")]
    public string[]? MyDataProperty { get; init; } = default!;
}
```


## PaginationQueryParametersBO
Depending on your application structure you may have a layer specific to Business logic that communicates with a data layer.  The `PaginationQueryParametersBO` represents the business object model of the pagination query parameters and is intended to be used in layers focused around logic rather that the API request layer.

Model Inheritance:
```csharp
using Dotnet.API.SDK.Models;
using Microsoft.AspNetCore.Mvc;

namespace MyAppNamespace;

public record MyBusinessDataQueryParametersBO
(
    string? MyFilter
)
: PaginationQueryParametersBO;
```

Mapping method example:
```csharp
internal static MyBusinessDataQueryParametersBO ToMyBusinessDataQueryParametersBO(this MyBusinessDataQueryParameters parameters)
{
    return new MyBusinessDataQueryParametersBO(
        parameters.MyFilter
    )
    {
        Page = parameters.Page ?? 1,
        PageSize = parameters.PageSize ?? 25
    };
}
```


## PaginationMetatData
`PaginationMetatData` offer properties for defining pagination data like the current page and record counts.  When returning data from your database you can create the meta data instance.  This is ideally paired with the [PaginationResponse](#paginationresponse) object.

Usage:
```csharp
public async Task GetManyAsync(int page = 1, int pageSize = 25)
{
    var totalCount = // TODO: Get the count of all items in your collection
    
    var results = // TODO: Get the results of your query and page request

    PaginationMetaData metaData = new(page, results.Count, pageSize, totalCount);
}
```


## PaginationResponse
`PaginationResponse` is a container class that enables generic wrapping of your collection of data to be returned along with pagination meta data.

```csharp
public async Task<PaginationResponse<TEntity>> GetManyAsync(int page = 1, int pageSize = 25)
{
    var totalCount = // TODO: Get the count of all items in your collection
    
    var results = // TODO: Get the results of your query and page request

    PaginationMetaData metaData = new(page, results.Count, pageSize, totalCount);
    return new PaginationResponse<TEntity>(results, metaData);
}
```


## TransactionResult
`TransactionResult` helps define the outcome of transactions that are run against a database.  The goal is to help provide additional data on a response where only the HTTP Status Code may not be sufficient.  For example such as returning a response for a bulk operation like updating 5 records on a request.  Depending on how the application needs to function to meet business requirements, it could be such that the API must return a succes status code even though one update may have failed.

Example:
```csharp
public async Task<TransactionResult> CreateManyAsync(IEnumerable<TEntity> entitiesToCreate, CancellationToken cancellationToken)
{
    if (!entitiesToCreate.Any())
    {
        _logger.LogInformation("There are no new entities to create...returning result");
        return new TransactionResult(DatabaseConstants.Created);
    }

    _logger.LogInformation("inserting new records");
    var createdCount = 0;
    foreach (var entity in entitiesToCreate)
    {
        // TODO: create the entity
        createdCount ++;
    }
    
    return new TransactionResult
    (
        entitiesToCreate.Count(),
        createdCount,
        DatabaseConstants.Created
    );
}
```