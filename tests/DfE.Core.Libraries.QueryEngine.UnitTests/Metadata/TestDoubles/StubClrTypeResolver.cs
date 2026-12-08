using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.QueryEngine.Metadata.Resolvers;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Metadata.TestDoubles;

[ExcludeFromCodeCoverage]
public sealed class StubClrTypeResolver : IClrTypeResolver
{
    private readonly Dictionary<string, Type> _types = new(StringComparer.OrdinalIgnoreCase);

    public void Register<T>()
    {
        Type type = typeof(T);
        if (type.FullName is not null)
        {
            _types[type.FullName] = type;
        }

        _types[type.Name] = type;
    }

    public Type? Resolve(string typeName)
    {
        return typeName is not null && _types.TryGetValue(typeName, out Type? type)
            ? type
            : null;
    }
}
