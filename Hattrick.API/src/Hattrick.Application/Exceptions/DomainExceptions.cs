using System;
using System.Diagnostics.CodeAnalysis;

namespace Hattrick.Application.Exceptions;


[ExcludeFromCodeCoverage]
public class ResourceNotFoundException : Exception
{
    public ResourceNotFoundException(string message) : base(message) { }
}
