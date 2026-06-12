using System;

namespace Adverzia.Sdk.Exceptions
{
    /// <summary>The API could not be reached (DNS, socket, TLS or timeout failure).</summary>
    public sealed class AdverziaConnectionException : AdverziaException
    {
        public AdverziaConnectionException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
