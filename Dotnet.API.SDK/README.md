# Overview
This SDK offers services commonly used in APIs.  Services are all provided from a common project and can be added flexibly.  The goal of this API is reduce the need to write common middleware and code connecting and injecting common services.

TODO: Break each feature into its own readme.  Then add links to each doc here

# Features
1. Base API controller to provide a common logging property and common API service tags
2. Exception Handling
    * Global exception handling and problem details to catch errors in the API and return a response
    * Custom exception interface to enable extending your app to add more custom exceptions which will automatically be useable by the Global Exception Handler
    * A custom NotFoundException to handle scenarios where data is not found but was expected to exist
3. Extensions to register common services
    * Azure App Configuration to connect to the Azure App Config service and get values by label and key filters
    * Configuration Extensions to read appsettings.json files
    * Exception Extensions to register a global exception handler and add problem details
    * Health Check Extensions to register a health endpoint from configuration settings or by specifying a custom route
    * API Versioning - currently by query string parameters
4. Health Check Response Writer middleware
5. Common API Models
    * Pagination Query Parameters for API endpoints that utilize pagination
6. ID Generator Utility if your application needs to generate IDs for entities before writing to a DB



## ApiControllerBase
Usage:
On application startup, typically in Program.cs call the method with the builder Services.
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


## Configuration Extensions
Dotnet APIs will read configuration values from several locations: appsettings.json, environment variables, and user secrets.  The code for reading configuration from each of these locations is common.  The SDK provides convenience methods for reading configuration values.

There are 3 different ways to add configuration to the builder configuration.

1. Use only the ConfigurationManager:
```csharp
using Dotnet.API.SDK.Extensions;

builder.Configuration.AddConfigSettings();

var app = builder.Build();
```

2. Use a class within an assembly to read configuration:
```csharp
using Dotnet.API.SDK.Extensions;

builder.Configuration.AddConfigSettings<Program>();

var app = builder.Build();
```

3. Use an assembly to read configuration:
```csharp
using Dotnet.API.SDK.Extensions;

builder.Configuration.AddConfigSettings(Assembly.GetExecutingAssembly());

var app = builder.Build();
```


## PaginationQueryParameters
The PaginationQueryParameters model is provided on the API SDK to provide a common model for accepting common pagination requests.  Page and PageSize are optional.  If used together with the PaginationQueryParametersBO model, the page and page size will default to 1 and 25 respectively.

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


## IdGenerator
The IdGenerator is a convenience class provided to generate entity ids.  This can be useful when writing to multiple different databases, ex: SQL and MongoDb.  This would most likely be used in an orchestrator class that handles calls to write data to databases to ensure that the same id is generated for entity data.

Usage:
```csharp
using Dotnet.API.SDK.Utils;

public async Task<object> CreateMyDataAsync(object request, CancellationToken cancellationToken)
{
    _logger.LogInformation("Adding new data");
    string newId = IdGenerator.GenerateId();
    
    // ... handle writing data

    return newData;
}
```
