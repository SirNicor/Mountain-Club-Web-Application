#nullable enable
namespace Application.Abstractions.Ports;

public interface ISlugGenerator
{
    string Generate(string source);
}