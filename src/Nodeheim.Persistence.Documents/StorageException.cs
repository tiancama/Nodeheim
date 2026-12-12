namespace Nodeheim.Persistence.Documents;

/// <summary>
/// Represents the exception with which a storage reports its failure.
/// </summary>
/// <remarks>
/// The original exception, if any, is in <see cref="Exception.InnerException"/>.
/// </remarks>
public sealed class StorageException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StorageException"/> class with the specified message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public StorageException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StorageException"/> class with the specified message and the
    /// original exception.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The original exception that caused the failure.</param>
    public StorageException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
