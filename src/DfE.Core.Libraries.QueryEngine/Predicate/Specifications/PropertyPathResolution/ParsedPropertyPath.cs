namespace DfE.Core.Libraries.QueryEngine.Predicate.Specifications.PropertyPathResolution;

public sealed record ParsedPropertyPath(
    bool IsCollection,
    string NavigationName,
    string RemainderPath
);

