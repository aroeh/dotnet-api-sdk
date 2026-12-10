# API Versioning
API Versioning is useful when adding features to APIs without impacting current users.  New features can be safely added on a new version of the API without impacting the previous version.  Versioning does require a more in-depth plan for handling versioned code in your solution and a maturity plan on deprecating and removing old versions.  The SDK provides the base functionality for adding API versioning to your endpoints.


## Versioning Method
API Versioning is currently by query string parameters.  By default, calls to the API require the `api-version` query string parameter.


## Setup
1. Add versioning to the builder services collection.
```csharp
using Dotnet.API.SDK.Extensions;

// Add API versioning to the controllers.  By default it is configured for query string versioning
// and requires the query string param api-version on calls to the API.
builder.Services.AddVersioning();

var app = builder.Build();
```

2. Optional: Add a version class to help manage versions
```csharp
namespace MyAppNamespace;

public static class ApiVersions
{
    public const string Latest = V1;
    public const string QueryParamVersion = $"?api-version={Latest}";

    public const string V1 = "1.0";

    public static string[] AllVersions => [
        V1
    ];
}
```

3. Add the ApiVersion attribute to your controllers
```csharp
using Asp.Versioning;

namespace MyAppNamespace;

// Optionally you can use the ApiVersions class instead of hard-coding the version
// [ApiVersion(ApiVersions.Latest)]
[ApiVersion("1.0")]
[Route("api/[controller]")]
public class MyApiControllerController()
{
}
```

4. Include `api-version` query parameter on http requests
```http
GET /api/myController?api-version=1.0&page=1&pageSize=25 HTTP/1.1
Host: localhost:5017
```