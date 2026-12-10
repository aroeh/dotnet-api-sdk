namespace Dotnet.API.SDK.Utils;

public static class IdGenerator
{
    /// <summary>
    /// Generates a new Guid.
    /// </summary>
    /// <param name="useLatestVersion">Use the latest version of Guid standards and formats if not <see langword="false"/></param>
    /// <returns>If <paramref name="useLatestVersion"/> is True a new Guid instance matching Version 7 RFC 9562 specs, otherwise a new New Guid instance.</returns>
    public static Guid GenerateId(bool useLatestVersion)
    {
        return useLatestVersion
            ? Guid.CreateVersion7()
            : Guid.NewGuid();
    }

    /// <summary>
    /// Generates a new Guid in string format.
    /// </summary>
    /// <param name="useLatestVersion">Use the latest version of Guid standards and formats if not <see langword="false"/></param>
    /// <param name="replaceChars">Characters to replace in the string format of the Guid.  If <see langword="null"/>, the guid is formated as is and returned as a string.</param>
    /// <param name="newChars">New characters to use in place of <paramref name="replaceChars"/>.  Defaults to an empty string if <see langword="null"/>.</param>
    /// <returns>If <paramref name="useLatestVersion"/> is True a new Guid instance matching Version 7 RFC 9562 specs, otherwise a new New Guid instance.</returns>
    public static string GenerateId(bool useLatestVersion = false, string? replaceChars = null, string? newChars = null)
    {
        string newId = GenerateId(useLatestVersion).ToString();

        return string.IsNullOrEmpty(replaceChars)
            ? newId
            : newId.Replace(replaceChars, newChars ?? "");
    }

    /// <summary>
    /// Generates a new Guid in string format.
    /// </summary>
    /// <param name="replaceChar">Character to replace in the string format of the Guid.</param>
    /// <param name="newChar">New character to use in place of the <paramref name="replaceChar"/>.</param>
    /// <param name="useLatestVersion">Use the latest version of Guid standards and formats if not <see langword="false"/></param>
    /// <returns>If <paramref name="useLatestVersion"/> is True a new Guid instance matching Version 7 RFC 9562 specs, otherwise a new New Guid instance.</returns>
    public static string GenerateId(char replaceChar, char newChar, bool useLatestVersion = false)
    {
        string newId = GenerateId(useLatestVersion).ToString();

        return newId.Replace(replaceChar, newChar);
    }

    /// <summary>
    /// Generates a new Guid.
    /// </summary>
    /// <param name="timestamp">DateTime offset to use for the Id generation timestamp.</param>
    /// <returns>A new Guid instance matching Version 7 RFC 9562 specs.</returns>
    public static Guid GenerateId(DateTimeOffset timestamp)
    {
        return Guid.CreateVersion7(timestamp);
    }

    /// <summary>
    /// Generates a new Guid in string format.
    /// </summary>
    /// <param name="timestamp">DateTime offset to use for the Id generation timestamp.</param>
    /// <param name="replaceChars">Characters to replace in the string format of the Guid.  If <see langword="null"/>, the guid is formated as is and returned as a string.</param>
    /// <param name="newChars">New characters to use in place of <paramref name="replaceChars"/>.  Defaults to an empty string if <see langword="null"/>.</param>
    /// <returns>A new Guid instance matching Version 7 RFC 9562 specs.</returns>
    public static string GenerateId(DateTimeOffset timestamp, string? replaceChars = null, string? newChars = null)
    {
        string newId = GenerateId(timestamp).ToString();

        return string.IsNullOrEmpty(replaceChars)
            ? newId
            : newId.Replace(replaceChars, newChars ?? "");
    }

    /// <summary>
    /// Generates a new Guid in string format.
    /// </summary>
    /// <param name="timestamp">DateTime offset to use for the Id generation timestamp.</param>
    /// <param name="replaceChar">Character to replace in the string format of the Guid.</param>
    /// <param name="newChar">New character to use in place of the <paramref name="replaceChar"/>.</param>
    /// <returns>A new Guid instance matching Version 7 RFC 9562 specs.</returns>
    public static string GenerateId(DateTimeOffset timestamp, char replaceChar, char newChar)
    {
        string newId = GenerateId(timestamp).ToString();

        return newId.Replace(replaceChar, newChar);
    }
}
