using MongoDB.Bson;

namespace Dotnet.API.MongoDb.SDK.Utils;

public static class IdGenerator
{
    /// <summary>
    /// Generates a new unique Id from the MongoDb <see cref="ObjectId"/>.
    /// </summary>
    /// <returns>New Unique Id</returns>
    public static string GenerateId() => ObjectId.GenerateNewId().ToString();

    /// <summary>
    /// Generates a new unique Id from the MongoDb <see cref="ObjectId"/> using the provided timestamp.
    /// </summary>
    /// <param name="timestamp">Id generation timestamp.</param>
    /// <returns>New Unique Id</returns>
    public static string GenerateId(DateTime timestamp) => ObjectId.GenerateNewId(timestamp).ToString();

    /// <summary>
    /// Generates a new unique Id from the MongoDb <see cref="ObjectId"/> using the provided timestamp.
    /// </summary>
    /// <param name="timestamp">Id generation timestamp.</param>
    /// <returns>New Unique Id</returns>
    public static string GenerateId(int timestamp) => ObjectId.GenerateNewId(timestamp).ToString();
}
