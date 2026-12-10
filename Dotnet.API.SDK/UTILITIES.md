# Utilities
The SDK provides utility classes to help with common tasks and functions.  The following are provided

* [IdGenerator](#idgenerator)


## IdGenerator
Depending on the configuration of your application there may be instances where you need to generate a unique identifier when saving entity data.  One such example, may be if your application is writing data to multiple databases and requires the same Id for entity data.  Databases may automatically generate the id and increment if designed to handle id generation, which could make it difficult to link or aggregate the data.

The `IdGenerator` is a convenience class provided to generate entity ids.  This class provides methods for generating unique ids using the .Net Guid object type.  The class is static and can be used directly within your application.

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
