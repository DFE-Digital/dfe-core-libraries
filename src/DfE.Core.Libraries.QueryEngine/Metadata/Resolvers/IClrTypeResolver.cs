namespace DfE.Core.Libraries.QueryEngine.Metadata.Resolvers;

public interface IClrTypeResolver
{
    Type? Resolve(string typeName);
}
