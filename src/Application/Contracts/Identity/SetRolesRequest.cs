#nullable enable
using System.Collections.Generic;

namespace Application.Contracts.Identity;

public sealed record SetRolesRequest(IReadOnlyList<int> RoleIds);