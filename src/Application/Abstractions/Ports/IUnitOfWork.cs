#nullable enable

using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions.Ports;

public interface IUnitOfWork
{
    Task<TResult> ExecuteAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        CancellationToken ct = default);

    Task ExecuteAsync(
        Func<CancellationToken, Task> action,
        CancellationToken ct = default);
}