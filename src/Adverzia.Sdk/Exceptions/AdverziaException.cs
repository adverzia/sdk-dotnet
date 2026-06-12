using System;

namespace Adverzia.Sdk.Exceptions
{
    /// <summary>Base type for all exceptions thrown by the Adverzia SDK.</summary>
    public abstract class AdverziaException : Exception
    {
        protected AdverziaException(string message) : base(message) { }

        protected AdverziaException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
