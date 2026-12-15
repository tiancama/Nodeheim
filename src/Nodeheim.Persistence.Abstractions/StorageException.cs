namespace Nodeheim.Persistence;

/// <summary>
/// Represents the exception with which a storage reports an environment error.
/// </summary>
/// <remarks>
/// The original exception, if any, is in <see cref="Exception.InnerException"/>.
/// </remarks>
public sealed class StorageException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StorageException"/> class.
    /// </summary>
    /// <param name="message">The message that describes the environment error.</param>
    public StorageException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StorageException"/> class.
    /// </summary>
    /// <param name="message">The message that describes the environment error.</param>
    /// <param name="innerException">The original exception.</param>
    public StorageException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
