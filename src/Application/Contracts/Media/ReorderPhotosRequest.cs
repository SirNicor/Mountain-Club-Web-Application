#nullable enable
using System.Collections.Generic;

namespace Application.Contracts.Media;

public sealed record ReorderPhotosRequest(IReadOnlyList<int> PhotoIds);