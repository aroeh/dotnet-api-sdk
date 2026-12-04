# Overview
Microsoft Azure is a cloud platform that offers a wealth of services and features.  Naturally many of those features are beneficial for APIs and other applications.  This SDK aims to help simplify code for adding and connecting to Azure services within your dotnet applications.

Supported features:
* Azure App Config


## Azure App Config
Azure App Configuration is a cloud service that can be used to securely store and retrieve application configuration settings.  It enables centralizing configuration settings for all applications and developers and if used properly can minimize the chances of secrets being exposed in code.  The SDK provides extensions for connecting to Azure App Configuration service and retrieving configuration values.

### Options
The SDK uses the options pattern to read and map application settings for connecting to an Azure App Config instance.

Example app settings json
```json
"AppConfiguration": {
  "Endpoint": "my-azure-app-endpoint",
  "ConnectionString": "my-azure-app-connection-string"
}
```

While two connection properties are available, Endpoint and ConnectionString, only one is needed and validation will ensure that only one is set.


### Label and Key Filters
Azure App Configuration values can be retrieved using filters.  There are 2 kinds of filters available: Label and Key filters.

- Label filters are used to get all configuration values matching the provided labels.  For example: get all configuration values for a DEV environment.
- Key filters are used to retrieve specific configuration values matching the key specified in Azure App Config.  ex: Get the AppName config value.

> At least one label filter is required to retrieve options from Azure App Config.


### Registration
```csharp
using Dotnet.API.SDK.Extensions;

// get additional app settings from Azure App Configuration using the environment as a label filter
builder.Configuration.AddAzureAppConfigSettings([builder.Environment.EnvironmentName]);

var app = builder.Build();
```


### Setup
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