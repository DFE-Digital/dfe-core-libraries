using System.Collections.ObjectModel;
using System.Globalization;

namespace DfE.Core.Libraries.QueryEngine.Builder;

public sealed class AliasAllocator
{
    private readonly Dictionary<Type, string> _map;
    private readonly HashSet<string> _used;

    public AliasAllocator()
    {
        _map = [];
        _used = [];
    }

    public string GetOrCreate(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        if (_map.TryGetValue(type, out string? existing))
        {
            return existing;
        }

        string baseAlias = type.Name[..1].ToLowerInvariant();
        string alias = baseAlias;
        int suffix = 1;

        while (!_used.Add(alias))
        {
            suffix++;
            alias = string.Concat(baseAlias, suffix.ToString(CultureInfo.InvariantCulture));
        }

        _map[type] = alias;
        return alias;
    }

    public IReadOnlyDictionary<Type, string> Snapshot() =>
        new ReadOnlyDictionary<Type, string>(new Dictionary<Type, string>(_map));
}
