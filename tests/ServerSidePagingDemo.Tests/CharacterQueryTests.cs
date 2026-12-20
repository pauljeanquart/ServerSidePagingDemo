using ServerSidePagingDemo.Data;

namespace ServerSidePagingDemo.Tests;

public class CharacterQueryTests
{
    [Fact]
    public void Normalize_fills_in_safe_defaults()
    {
        var q = new CharacterQuery
        {
            Search = "   ", SpeciesId = 0, HomeworldId = -3, Affiliation = "", Role = null,
            Sort = "Name; DROP TABLE Characters", Dir = "sideways", Page = -5, PageSize = 7,
        }.Normalize();

        Assert.Null(q.Search);
        Assert.Null(q.SpeciesId);
        Assert.Null(q.HomeworldId);
        Assert.Null(q.Affiliation);
        Assert.Equal("name", q.Sort);
        Assert.Equal("asc", q.Dir);
        Assert.Equal(1, q.Page);
        Assert.Equal(CharacterQuery.DefaultPageSize, q.PageSize);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(25)]
    [InlineData(50)]
    [InlineData(100)]
    public void Normalize_keeps_allowed_page_sizes(int size) =>
        Assert.Equal(size, new CharacterQuery { PageSize = size }.Normalize().PageSize);

    [Fact]
    public void Normalize_trims_and_shortens_search_and_lowercases_sort()
    {
        var q = new CharacterQuery { Search = "  " + new string('x', 300) + " ", Sort = "BOUNTY", Dir = "DESC" }.Normalize();
        Assert.Equal(100, q.Search!.Length);
        Assert.Equal("bounty", q.Sort);
        Assert.True(q.Descending);
    }
}
