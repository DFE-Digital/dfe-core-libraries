using DfE.Core.Libraries.QueryEngine.Metadata.Resolvers;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Metadata.Resolvers
{
    public sealed class ClrTypeResolverTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("\t\r\n")]
        public void Resolve_NullOrWhitespaceTypeName_ReturnsNull(string? typeName)
        {
            // arrange
            ClrTypeResolver resolver = new();

            // act
            Type? resolved = resolver.Resolve(typeName!);

            // assert
            Assert.Null(resolved);
        }

        [Fact]
        public void Resolve_ExactFullName_ReturnsExpectedType()
        {
            // arrange
            ClrTypeResolver resolver = new();
            string fullName = typeof(UniqueResolverTargetEntity).FullName!;

            // act
            Type? resolved = resolver.Resolve(fullName);

            // assert
            Assert.Equal(typeof(UniqueResolverTargetEntity), resolved);
        }

        [Fact]
        public void Resolve_FullNameCaseInsensitive_ReturnsExpectedType()
        {
            // arrange
            ClrTypeResolver resolver = new();
            string lowerFullName = typeof(UniqueResolverTargetEntity).FullName!.ToLowerInvariant();

            // act
            Type? resolved = resolver.Resolve(lowerFullName);

            // assert
            Assert.Equal(typeof(UniqueResolverTargetEntity), resolved);
        }

        [Fact]
        public void Resolve_UniqueShortName_ReturnsExpectedType()
        {
            // arrange
            ClrTypeResolver resolver = new();
            string shortName = nameof(UniqueResolverTargetEntity);

            // act
            Type? resolved = resolver.Resolve(shortName);

            // assert
            Assert.Equal(typeof(UniqueResolverTargetEntity), resolved);
        }

        [Fact]
        public void Resolve_ShortNameCaseInsensitive_ReturnsExpectedType()
        {
            // arrange
            ClrTypeResolver resolver = new();
            string upperShortName = nameof(UniqueResolverTargetEntity).ToUpperInvariant();

            // act
            Type? resolved = resolver.Resolve(upperShortName);

            // assert
            Assert.Equal(typeof(UniqueResolverTargetEntity), resolved);
        }

        [Fact]
        public void Resolve_NonExistentTypeName_ReturnsNull()
        {
            // arrange
            ClrTypeResolver resolver = new();

            // act
            Type? resolved = resolver.Resolve("DfE.Core.Libraries.QueryEngine.DoesNotExistEntity");

            // assert
            Assert.Null(resolved);
        }

        [Fact]
        public void Resolve_AmbiguousShortName_ThrowsInvalidOperationException()
        {
            // arrange
            ClrTypeResolver resolver = new();

            // act & assert
            InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
                () => resolver.Resolve("SharedAmbiguousEntity"));

            Assert.Contains("SharedAmbiguousEntity", exception.Message);
        }

        [Fact]
        public void Resolve_DisambiguatedByFullName_ReturnsSpecificType()
        {
            // arrange
            ClrTypeResolver resolver = new();
            string fullName = typeof(FirstNamespace.SharedAmbiguousEntity).FullName!;

            // act
            Type? resolved = resolver.Resolve(fullName);

            // assert
            Assert.Equal(typeof(FirstNamespace.SharedAmbiguousEntity), resolved);
        }

        private sealed class UniqueResolverTargetEntity
        {
            public int Id { get; init; }
        }
    }
}

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Metadata.Resolvers.FirstNamespace
{
    internal sealed class SharedAmbiguousEntity
    {
        public int Id { get; init; }
    }
}

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Metadata.Resolvers.SecondNamespace
{
    internal sealed class SharedAmbiguousEntity
    {
        public string Name { get; init; } = string.Empty;
    }
}
