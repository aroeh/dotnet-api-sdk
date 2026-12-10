# Configuration
Dotnet APIs will read configuration values from several locations: appsettings.json, environment variables, and user secrets.  The code for reading configuration from each of these locations is common.  The SDK provides convenience methods for reading configuration values.


## Extensions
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