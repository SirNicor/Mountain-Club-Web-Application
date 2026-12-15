#nullable enable
using System;
using System.Linq;

namespace Api.Http;

public static class QueryParsing
{
    public static int[]? ParseIds(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;

        var ids = raw
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(part => int.TryParse(part, out var value) ? value : (int?)null)
            .Where(value => value.HasValue)
            .Select(value => value!.Value)
            .Distinct()
            .ToArray();

        return ids.Length == 0 ? null : ids;
    }
}