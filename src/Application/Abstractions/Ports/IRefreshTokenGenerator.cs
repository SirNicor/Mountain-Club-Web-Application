#nullable enable

namespace Application.Abstractions.Ports;

public interface IRefreshTokenGenerator
{
    string Generate();
}