using System.Collections.ObjectModel;
using System.Globalization;
using DfE.Core.Libraries.QueryEngine.Builder;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder;

public sealed class AliasAllocatorTests
{
    [Fact]
    public void GetOrCreate_NullType_ThrowsArgumentNullException()
    {
        // arrange
        AliasAllocator allocator = new();

        // assert
        Assert.Throws<ArgumentNullException>(() => allocator.GetOrCreate(null!));
    }

    [Fact]
    public void GetOrCreate_FirstCallForType_ReturnsLowercaseFirstLetter()
    {
        // arrange
        AliasAllocator allocator = new();

        // act
        string alias = allocator.GetOrCreate(typeof(SearchAggregate));

        // assert
        Assert.Equal("s", alias);
    }

    [Fact]
    public void GetOrCreate_CalledRepeatedlyWithSameType_ReturnsSameAliasWithoutNewAllocation()
    {
        // arrange
        AliasAllocator allocator = new();

        // act
        string first = allocator.GetOrCreate(typeof(Provider));
        string second = allocator.GetOrCreate(typeof(Provider));

        // assert
        Assert.Equal("p", first);
        Assert.Equal("p", second);
        Assert.Single(allocator.Snapshot());
    }

    [Fact]
    public void GetOrCreate_DistinctTypesWithDifferentInitials_ReturnDistinctLowercaseAliases()
    {
        // arrange
        AliasAllocator allocator = new();

        // act
        string providerAlias = allocator.GetOrCreate(typeof(Provider));
        string groupAlias = allocator.GetOrCreate(typeof(Group));
        string addressAlias = allocator.GetOrCreate(typeof(Address));

        // assert
        Assert.Equal("p", providerAlias);
        Assert.Equal("g", groupAlias);
        Assert.Equal("a", addressAlias);
    }

    [Fact]
    public void GetOrCreate_CollidingInitialLetters_AssignsIncrementedSuffixesStartingAtTwo()
    {
        // arrange
        AliasAllocator allocator = new();

        // act
        string first = allocator.GetOrCreate(typeof(School));
        string second = allocator.GetOrCreate(typeof(Student));
        string third = allocator.GetOrCreate(typeof(Subject));
        string fourth = allocator.GetOrCreate(typeof(Section));

        // assert
        Assert.Equal("s", first);
        Assert.Equal("s2", second);
        Assert.Equal("s3", third);
        Assert.Equal("s4", fourth);
    }

    [Fact]
    public void GetOrCreate_NonInvariantCurrentCulture_UsesInvariantDigitsForSuffix()
    {
        // arrange
        CultureInfo originalCulture = CultureInfo.CurrentCulture;
        CultureInfo originalUiCulture = CultureInfo.CurrentUICulture;

        try
        {
            CultureInfo arabicCulture = new CultureInfo("ar-SA");
            CultureInfo.CurrentCulture = arabicCulture;
            CultureInfo.CurrentUICulture = arabicCulture;

            AliasAllocator allocator = new AliasAllocator();

            // act
            string first = allocator.GetOrCreate(typeof(School));
            string second = allocator.GetOrCreate(typeof(Student));

            // assert
            Assert.Equal("s", first);
            Assert.Equal("s2", second);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
            CultureInfo.CurrentUICulture = originalUiCulture;
        }
    }

    [Fact]
    public void Snapshot_EmptyAllocator_ReturnsEmptyReadOnlyDictionary()
    {
        // arrange
        AliasAllocator allocator = new();

        // act
        IReadOnlyDictionary<Type, string> snapshot = allocator.Snapshot();

        // assert
        Assert.Empty(snapshot);
        Assert.IsType<ReadOnlyDictionary<Type, string>>(snapshot, exactMatch: false);
    }

    [Fact]
    public void Snapshot_ReturnsCurrentMappingsAndIsIsolatedFromSubsequentAllocations()
    {
        // arrange
        AliasAllocator allocator = new();
        allocator.GetOrCreate(typeof(School));

        // act
        IReadOnlyDictionary<Type, string> snapshotBefore = allocator.Snapshot();
        allocator.GetOrCreate(typeof(Group));
        IReadOnlyDictionary<Type, string> snapshotAfter = allocator.Snapshot();

        // assert
        Assert.Single(snapshotBefore);
        Assert.Equal("s", snapshotBefore[typeof(School)]);
        Assert.False(snapshotBefore.ContainsKey(typeof(Group)));

        Assert.Equal(2, snapshotAfter.Count);
        Assert.Equal("s", snapshotAfter[typeof(School)]);
        Assert.Equal("g", snapshotAfter[typeof(Group)]);
    }

    private sealed class SearchAggregate;
    private sealed class Provider;
    private sealed class Group;
    private sealed class Address;
    private sealed class School;
    private sealed class Student;
    private sealed class Subject;
    private sealed class Section;
}
