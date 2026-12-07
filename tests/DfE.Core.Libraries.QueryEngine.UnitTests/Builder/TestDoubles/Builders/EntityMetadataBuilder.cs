using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles.Stubs;
using System.Diagnostics.CodeAnalysis;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles.Builders;

[ExcludeFromCodeCoverage]
public sealed class EntityMetadataBuilder
{
    private string _schema = "core";
    private string _table = "search_aggregate";
    private readonly Dictionary<string, string> _propertyToColumn = new();

    public static EntityMetadataBuilder ForProvider() =>
        new EntityMetadataBuilder()
            .WithSchema("core")
            .WithTable("search_aggregate")
            .WithColumn(nameof(StubProvider.ProviderName), "provider_name");

    public EntityMetadataBuilder WithSchema(string schema)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(schema);
        _schema = schema;
        return this;
    }

    public EntityMetadataBuilder WithTable(string table)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(table);
        _table = table;
        return this;
    }

    public EntityMetadataBuilder WithColumn(string propertyName, string columnName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(propertyName);
        ArgumentException.ThrowIfNullOrWhiteSpace(columnName);
        _propertyToColumn[propertyName] = columnName;
        return this;
    }

    public EntityMetadata Build() =>
        new()
        {
            Schema = _schema,
            Table = _table,
            PropertyToColumn = new Dictionary<string, string>(_propertyToColumn)
        };
}
