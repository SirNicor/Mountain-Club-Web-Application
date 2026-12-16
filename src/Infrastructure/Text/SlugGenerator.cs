#nullable enable
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Application.Abstractions.Ports;

namespace Infrastructure.Text;

public sealed class SlugGenerator : ISlugGenerator
{
    private static readonly Dictionary<char, string> Map = new()
    {
        ['а'] = "a", ['б'] = "b", ['в'] = "v", ['г'] = "g", ['д'] = "d",
        ['е'] = "e", ['ё'] = "e", ['ж'] = "zh", ['з'] = "z", ['и'] = "i",
        ['й'] = "y", ['к'] = "k", ['л'] = "l", ['м'] = "m", ['н'] = "n",
        ['о'] = "o", ['п'] = "p", ['р'] = "r", ['с'] = "s", ['т'] = "t",
        ['у'] = "u", ['ф'] = "f", ['х'] = "h", ['ц'] = "ts", ['ч'] = "ch",
        ['ш'] = "sh", ['щ'] = "sch", ['ъ'] = "", ['ы'] = "y", ['ь'] = "",
        ['э'] = "e", ['ю'] = "yu", ['я'] = "ya"
    };

    public string Generate(string source)
    {
        if (string.IsNullOrWhiteSpace(source)) return "article";
        var builder = new StringBuilder();
        foreach (var ch in source.ToLowerInvariant())
        {
            if (Map.TryGetValue(ch, out var lat)) builder.Append(lat);
            else if ((ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9')) builder.Append(ch);
            else builder.Append('-');
        }
        var slug = Regex.Replace(builder.ToString(), "-{2,}", "-").Trim('-');
        return slug.Length == 0 ? "article" : slug;
    }
}