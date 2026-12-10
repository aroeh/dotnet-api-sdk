# .NET API SDK
This SDK offers services commonly used in APIs.  Services are all provided from a common project and can be added flexibly.  The goal of this API is reduce the need to write common middleware and code connecting and injecting common services.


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


# Table of Contents
1. [Configuration](CONFIGURATION.md)
2. [Models and Interfaces](MODELSANDINTERFACES.md)
3. [Health Checks](HEALTHCHECK.md)
4. [Exceptions](EXCEPTIONS.md)
5. [API Versioning](VERSIONING.md)
6. [Utilities](UTILITIES.md)
