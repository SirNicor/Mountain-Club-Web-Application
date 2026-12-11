#nullable enable

using System;

namespace Application.Abstractions.Ports;

public interface ISortFieldValidator<TSortField>
    where TSortField : struct, Enum
{
    bool IsSupported(TSortField sortField);

    string ResolveColumn(TSortField sortField);
}