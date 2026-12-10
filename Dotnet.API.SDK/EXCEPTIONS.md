# API Exceptions
Exception Handling is useful for catching errors in your API and returning a response.  The SDK provides the following features:
* Global exception handling and problem details to catch errors in the API and return a response
* Custom exception interface to enable extending your app to add more custom exceptions which will automatically be useable by the Global Exception Handler
* A custom NotFoundException to handle scenarios where data is not found but was expected to exist

The SDK provides Exception Extensions to register a global exception handler and add problem details.  See [Setup](#setup) to register it in your application.


## Global Exception Handler
The SDK provides a built in class named `GlobalExceptionHandler`.  This class provides the following:
* Logs exceptions that occur within the application with a trace id.
* Gets Problem Details for common exceptions like Timeouts, Internal Server Errors, etc.
* Gets Problem Details for custom app exceptions that implement the [ICustomException](#icustomexception) interface

See [Setup](#setup) to register it in your application.


## ICustomException
The `ICustomException` is provided to simplify setup of extending the application to add more custom exceptions.  By adding the interface implementation to a new exception class, it will automatically be available for use by the API SDKs provided global exception middleware

Usage:
```csharp
using Dotnet.API.SDK.Exceptions;

namespace MyAppNamespace;

public class MyCustomException : Exception, ICustomException
{
    public int StatusCode => (int)HttpStatusCode.NotFound;
    public string Title => "My Exception Title";
    public string DataKey => "MyExceptionDataKey";

    // TODO: Add Custom Exception Properties
    public string? MyCustomExceptionProperty { get; }


    public MyCustomException(string msg)
        : base(msg) { }

    public MyCustomException(string msg, Exception innerException)
        : base(msg, innerException) { }

    // TODO: Use the custom properties within constructors to allow callers to pass in additional data for problem details
    public MyCustomException(string msg, string customProperty)
        : this(msg)
    {
        MyCustomExceptionProperty = customProperty;
        Data.Add(DataKey, MyCustomExceptionProperty);
    }

    public MyCustomException(string msg, Exception innerException, string customProperty)
        : this(msg, innerException)
    {
        MyCustomExceptionProperty = customProperty;
        Data.Add(DataKey, MyCustomExceptionProperty);
    }
}
```


## Not Found Exception
The `NotFoundException` is useful when you need to validate that data exists before processing further.  For example, when updating an entity you it is beneficial to check if the entity can be found before attempting an update operation.

Usage:
```csharp
using Dotnet.API.SDK.Exceptions;

public async Task<bool> UpdateMyDataAsync(string id, object request, CancellationToken cancellationToken)
{
    _ = await GetMyDataAsync(id, cancellationToken) ?? throw new NotFoundException("Data does not exist.  Unable to update.", id);

    // ... update data logic
}
```


## Setup
On application startup, typically in `Program.cs` call the method with the builder Services.
```csharp
using Dotnet.API.SDK.Extensions;

// register the global exception handler middleware
builder.Services.AddExceptionHandlerAndProblemDetails();

var app = builder.Build();

// instruct the application to use the exception handling middleware
app.UseExceptionHandler();
```


## Custom Exception Handler
If needed you can extend the exception handling for your application by adding and registering your own custom exception handler.  Here is a basic example to illustrate a custom handler and registration.

```csharp
public class MyCustomExceptionHandler : IExceptionHandler
{
    private readonly ILogger<CustomExceptionHandler> logger;

    public CustomExceptionHandler(ILoggerFactory logFactory)
    {
        logFactory = LoggerFactory.Create(builder =>
        {
            builder.AddJsonConsole(options =>
                options.JsonWriterOptions = new JsonWriterOptions()
                {
                    Indented = true
                });
        });
        logger = logFactory.CreateLogger<CustomExceptionHandler>();
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, exception.Message, new { TraceId = httpContext.TraceIdentifier });

        ProblemDetails problemDetails = new()
        {
            Type = exception.GetType().Name
        };
        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        // TODO: register other problem detail extensions as needed

        // TODO: set or update problem detail properties based on exception type

        httpContext.Response.StatusCode = problemDetails.Status is null ? 500 : problemDetails.Status.Value;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
```

```csharp
using Dotnet.API.SDK.Extensions;

// register the global exception handler middleware
builder.Services.AddExceptionHandlerAndProblemDetails<MyCustomExceptionHandler>();

var app = builder.Build();

// instruct the application to use the exception handling middleware
app.UseExceptionHandler();
```