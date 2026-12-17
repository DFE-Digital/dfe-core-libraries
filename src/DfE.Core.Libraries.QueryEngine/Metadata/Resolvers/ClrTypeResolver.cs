namespace DfE.Core.Libraries.QueryEngine.Metadata.Resolvers;

public sealed class ClrTypeResolver : IClrTypeResolver
{
    public Type? Resolve(string typeName)
    {
        if (string.IsNullOrWhiteSpace(typeName))
        {
            return null;
        }

        Type[] loadedTypes =
            [.. AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(assembly =>
                {
                    try { return assembly.GetTypes(); }
                    catch { return Type.EmptyTypes; }
                })
                .Distinct()];

        Type[] fullNameMatches =
            [.. loadedTypes.Where(type =>
                type.FullName?.Equals(typeName, StringComparison.OrdinalIgnoreCase) == true)];

        if (fullNameMatches.Length == 1)
        {
            return fullNameMatches[0];
        }

        if (fullNameMatches.Length > 1)
        {
            throw new InvalidOperationException(
                $"Ambiguous CLR full type name '{typeName}' in metadata configuration.");
        }

        Type[] shortNameMatches =
            [.. loadedTypes.Where(type =>
                type.Name.Equals(typeName, StringComparison.OrdinalIgnoreCase))];

        return shortNameMatches.Length switch
        {
            0 => null,
            1 => shortNameMatches[0],
            _ => throw new InvalidOperationException(
                $"Ambiguous CLR type name '{typeName}' in metadata configuration.")
        };
    }
}
