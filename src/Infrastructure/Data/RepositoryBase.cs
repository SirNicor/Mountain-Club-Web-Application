using Infrastructure.Abstractions;

namespace Infrastructure.Data;

public abstract class RepositoryBase
{
    protected IDbSession Session { get; }

    protected RepositoryBase(IDbSession session) => Session = session;
}
