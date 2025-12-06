using System;

namespace Hattrick.Application.Shared;

public interface IUseCaseCustom<in Input, out Output>
{
       Output Execute(Input input, CancellationToken ct = default);
}