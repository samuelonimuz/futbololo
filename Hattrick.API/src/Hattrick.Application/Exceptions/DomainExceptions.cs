using System;
using System.Diagnostics.CodeAnalysis;

namespace Hattrick.Application.Exceptions;
[ExcludeFromCodeCoverage]
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
    public ValidationException(string message, Exception innerException) : base(message, innerException) { }
}

[ExcludeFromCodeCoverage]
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
    public DomainException(string message, Exception innerException) : base(message, innerException) { }
}

[ExcludeFromCodeCoverage]
public class ResourceNotFoundException : Exception
{
    public ResourceNotFoundException(string message) : base(message) { }
    public ResourceNotFoundException(string message, Exception innerException) : base(message, innerException) { }
}
