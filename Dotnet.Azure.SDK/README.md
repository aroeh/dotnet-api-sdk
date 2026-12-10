# Overview
Microsoft Azure is a cloud platform that offers a wealth of services and features.  Naturally many of those features are beneficial for APIs and other applications.  This SDK aims to help simplify code for adding and connecting to Azure services within your dotnet applications.

Supported features:
* Azure App Config
* Azure App Config Feature Flags


# App Config

Azure App Configuration is a cloud service that can be used to securely store and retrieve application configuration settings.  It enables centralizing configuration settings for all applications and developers and if used properly can minimize the chances of secrets being exposed in code.  The SDK provides extensions for connecting to Azure App Configuration service and retrieving configuration values.

## Options
The SDK uses the options pattern to read and map application settings for connecting to an Azure App Config instance.

Example app settings json
```json
"AppConfiguration": {
  "Endpoint": "my-azure-app-endpoint",
  "ConnectionString": "my-azure-app-connection-string"
}
```

While two connection properties are available, Endpoint and ConnectionString, only one is needed and validation will ensure that only one is set.


## Label and Key Filters
Azure App Configuration values can be retrieved using filters.  There are 2 kinds of filters available: Label and Key filters.

- Label filters are used to get all configuration values matching the provided labels.  For example: get all configuration values for a DEV environment.
- Key filters are used to retrieve specific configuration values matching the key specified in Azure App Config.  ex: Get the AppName config value.

> At least one label filter is required to retrieve options from Azure App Config.


## Registration
```csharp
using Dotnet.API.SDK.Extensions;

// get additional app settings from Azure App Configuration using the environment as a label filter
builder.Configuration.AddAzureAppConfigSettings([builder.Environment.EnvironmentName]);

var app = builder.Build();
```


## Setup
1. Add the following configuration settings to your application.  Use a secure vault or secrets.
```json
"AppConfiguration": {
  "Endpoint": "my-azure-app-endpoint",
  "ConnectionString": "my-azure-app-connection-string"
}
```

> Set either Endpoint or ConnectionString.  Validation will ensure that only one is set.


2. Add Azure App Config values to the app configuration, typically in `Program.cs`.
```csharp
using Dotnet.API.SDK.Extensions;

builder.Configuration.AddAzureAppConfigSettings([builder.Environment.EnvironmentName]);

var app = builder.Build();
```


# Feature Flags
Feature Flag management is another component of the Azure App Configuration service.  Feature flags are useful for controlling availability for functionality in your application.  Availabililty can simply be a state of on/off, or it can be limited to users and groups for testing a rollout of new experimental features.

Since Feature Flags are a component of Azure App Configuration much of the setup will be the same.

## Options
The SDK uses the options pattern to read and map application settings for connecting to an Azure App Config instance.

Example app settings json
```json
"AppConfiguration": {
  "Endpoint": "my-azure-app-endpoint",
  "ConnectionString": "my-azure-app-connection-string"
}
```

While two connection properties are available, Endpoint and ConnectionString, only one is needed and validation will ensure that only one is set.


## Label and Key Filters
Azure App Configuration values can be retrieved using filters.  There are 2 kinds of filters available: Label and Key filters.

- Label filters are used to get all configuration values matching the provided labels.  For example: get all configuration values for a DEV environment.
- Key filters are used to retrieve specific configuration values matching the key specified in Azure App Config.  ex: Get the AppName config value.

> At least one label filter is required to retrieve options from Azure App Config.


## Registration

```csharp
using Dotnet.API.SDK.Extensions;

builder.Configuration.AddAzureAppConfigFeatureFlags(builder.Services, [builder.Environment.EnvironmentName]);

var app = builder.Build();
```


## Feature Managers

The service registration adds two feature manager classes for use: `FeatureManager` and `IFeatureManagerRepo`.

`FeatureManager` is included with the Azure App Configuration and is registered with a singleton instance.  It provides the main functionality for working with Feature Flags.
`IFeatureManagerRepo` is a convenience repo which handles some simplification of retrieving values from feature flags and has a scoped instance registered in the app services.

For example, you may have a feature flag that uses several different variant values to return based on the current user.
Both manager classes can be used to get the value, but the `FeatureManager` class will return the full variant object which contains additional data like the feature flag name and configuration.

`IFeatureManagerRepo` will simply return the current configured variant value and nothing more.

Depending on your needs, you have the option to use either or both.


## Setup
1. Add the following configuration settings to your application.  Use a secure vault or secrets.  Note that the same settings apply to both the Azure App Configuration Feature Flags and is only needed once if using both Configuration and Feature Flags.

```json
"AppConfiguration": {
  "Endpoint": "my-azure-app-endpoint",
  "ConnectionString": "my-azure-app-connection-string"
}
```

> Set either Endpoint or ConnectionString.  Validation will ensure that only one is set.

2. Add Azure App Config and Feature Flags to the app configuration and then use them, typically in `Program.cs`.
```csharp
using Dotnet.API.SDK.Extensions;

builder.Configuration.AddAzureAppConfigFeatureFlags(builder.Services, [builder.Environment.EnvironmentName]);

var app = builder.Build();

app.UseAzureAppConfiguration();

app.Run();
```

3. Inject one or both of the feature managers into into your class

Basic toggled enabled/disabled flag using the `FeatureManager`.

```csharp
using Microsoft.FeatureManagement;

public class MyClass(FeatureManager featureManager)
{
  private readonly FeatureManager _featureManager = featureManager;
  
  public async Task MyClassMethod(CancellationToken cancellationToken)
  {
    if (await _featureManager.IsEnabledAsync("myFlagName", cancellationToken))
    {
      // handle scenarios where the feature flag is enabled
    }
    else
    {
      // handle scenarios where the feature is not enabled
    }
  }

  // ... class methods
}
```

Basic toggled enabled/disabled flag using the `IFeatureManagerRepo`.

```csharp
using Microsoft.FeatureManagement;

public class MyClass(IFeatureManagerRepo featureManager)
{
  private readonly IFeatureManagerRepo _featureManager = featureManager;
  
  public async Task MyClassMethod(CancellationToken cancellationToken)
  {
    if (await _featureManager.IsEnabledAsync("myFlagName", cancellationToken))
    {
      // handle scenarios where the feature flag is enabled
    }
    else
    {
      // handle scenarios where the feature is not enabled
    }
  }

  // ... class methods
}
```
