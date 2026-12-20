using Dapper;
using ServerSidePagingDemo.Data;
using ServerSidePagingDemo.Data.Models;

namespace ServerSidePagingDemo.Tests;

public class CharacterRepositoryTests(DatabaseFixture db) : IClassFixture<DatabaseFixture>
{
    private CharacterRepository Repo => db.Repository;

    /// <summary>Reads every row the filters match, page by page, through the repository itself.</summary>
    private async Task<List<CharacterRow>> ReadAllPages(CharacterQuery query)
    {
        var rows = new List<CharacterRow>();
        for (var page = 1; ; page++)
        {
            var q = query.Clone();
            q.Page = page;
            q.PageSize = 100;
            var result = await Repo.GetPageAsync(q);
            rows.AddRange(result.Items);
            if (!result.HasNext) return rows;
        }
    }

    [Fact]
    public async Task Default_query_returns_first_25_rows_sorted_by_name()
    {
        var result = await Repo.GetPageAsync(new CharacterQuery());

        Assert.Equal(1000, result.TotalCount);
        Assert.Equal(25, result.Items.Count);
        Assert.Equal(1, result.Page);
        Assert.Equal(40, result.TotalPages);
        Assert.Equal(result.Items.Select(r => r.Name).OrderBy(n => n, StringComparer.OrdinalIgnoreCase), result.Items.Select(r => r.Name));
    }

    [Fact]
    public async Task Paging_through_every_page_returns_each_row_once()
    {
        var rows = await ReadAllPages(new CharacterQuery());
        Assert.Equal(1000, rows.Count);
        Assert.Equal(1000, rows.Select(r => r.Id).Distinct().Count());
    }

    [Fact]
    public async Task Last_page_holds_the_remainder()
    {
        var result = await Repo.GetPageAsync(new CharacterQuery { PageSize = 50, Page = 20 });
        Assert.Equal(50, result.Items.Count);
        Assert.False(result.HasNext);
        Assert.Equal(951, result.FirstItemNumber);
        Assert.Equal(1000, result.LastItemNumber);
    }

    [Fact]
    public async Task Page_past_the_end_shows_the_last_page()
    {
        var result = await Repo.GetPageAsync(new CharacterQuery { Page = 9999, PageSize = 100 });
        Assert.Equal(10, result.Page);
        Assert.Equal(100, result.Items.Count);
    }

    [Theory]
    [InlineData("age")]
    [InlineData("bounty")]
    public async Task Numeric_columns_sort_both_ways(string column)
    {
        Func<CharacterRow, int> value = column == "age" ? r => r.Age : r => r.Bounty;

        var asc = await ReadAllPages(new CharacterQuery { Sort = column, Dir = "asc" });
        var desc = await ReadAllPages(new CharacterQuery { Sort = column, Dir = "desc" });

        Assert.Equal(asc.Select(value).Order(), asc.Select(value));
        Assert.Equal(desc.Select(value).OrderDescending(), desc.Select(value));
    }

    [Theory]
    [InlineData("name")]
    [InlineData("species")]
    [InlineData("homeworld")]
    [InlineData("sector")]
    [InlineData("affiliation")]
    [InlineData("role")]
    public async Task Text_columns_sort_case_insensitively(string column)
    {
        Func<CharacterRow, string> value = column switch
        {
            "name" => r => r.Name,
            "species" => r => r.Species,
            "homeworld" => r => r.Homeworld,
            "sector" => r => r.Sector,
            "affiliation" => r => r.Affiliation,
            _ => r => r.Role,
        };

        var desc = await ReadAllPages(new CharacterQuery { Sort = column, Dir = "desc" });
        Assert.Equal(desc.Select(value).OrderDescending(StringComparer.OrdinalIgnoreCase), desc.Select(value));
    }

    [Fact]
    public async Task Ship_sort_puts_characters_without_a_ship_first()
    {
        var rows = await ReadAllPages(new CharacterQuery { Sort = "ship" });
        var firstWithShip = rows.FindIndex(r => r.Ship is not null);
        Assert.True(firstWithShip > 0);
        Assert.All(rows.Take(firstWithShip), r => Assert.Null(r.Ship));
        Assert.All(rows.Skip(firstWithShip), r => Assert.NotNull(r.Ship));
    }

    [Fact]
    public async Task Unknown_sort_is_ignored_and_the_table_survives()
    {
        var result = await Repo.GetPageAsync(new CharacterQuery { Sort = "Name; DROP TABLE Characters; --" });
        Assert.Equal(1000, result.TotalCount);
        Assert.Equal(1000, await Repo.CountAllAsync());
    }

    [Fact]
    public async Task Species_filter_matches_the_database_count()
    {
        using var c = db.Factory.Open();
        var expected = c.ExecuteScalar<int>("SELECT COUNT(*) FROM Characters WHERE SpeciesId = 3");
        var speciesName = c.ExecuteScalar<string>("SELECT Name FROM Species WHERE Id = 3");

        var rows = await ReadAllPages(new CharacterQuery { SpeciesId = 3 });

        Assert.True(expected > 0);
        Assert.Equal(expected, rows.Count);
        Assert.All(rows, r => Assert.Equal(speciesName, r.Species));
    }

    [Fact]
    public async Task Search_is_case_insensitive_and_covers_name_planet_species_and_ship()
    {
        var all = await ReadAllPages(new CharacterQuery());
        const string term = "VOR";
        bool Has(string? s) => s?.Contains(term, StringComparison.OrdinalIgnoreCase) == true;
        var expected = all.Where(r => Has(r.Name) || Has(r.Species) || Has(r.Homeworld) || Has(r.Ship)).Select(r => r.Id).Order();

        var found = await ReadAllPages(new CharacterQuery { Search = term });

        Assert.NotEmpty(found);
        Assert.Equal(expected, found.Select(r => r.Id).Order());
    }

    [Theory]
    [InlineData("%")]
    [InlineData("_")]
    [InlineData("' OR 1=1 --")]
    public async Task Search_treats_wildcards_and_quotes_as_plain_text(string term)
    {
        var result = await Repo.GetPageAsync(new CharacterQuery { Search = term });
        Assert.Equal(0, result.TotalCount);
        Assert.Empty(result.Items);
        Assert.Equal(1, result.TotalPages);
    }

    [Fact]
    public async Task Combined_filters_sort_and_page_match_an_in_memory_query()
    {
        var all = await ReadAllPages(new CharacterQuery());
        var query = new CharacterQuery { Affiliation = "independent", Search = "a", Sort = "age", Dir = "desc", PageSize = 10, Page = 3 };

        var expected = all
            .Where(r => r.Affiliation == "Independent"
                && new[] { r.Name, r.Species, r.Homeworld, r.Ship }.Any(s => s?.Contains('a', StringComparison.OrdinalIgnoreCase) == true))
            .OrderByDescending(r => r.Age).ThenByDescending(r => r.Id)
            .ToList();

        var result = await Repo.GetPageAsync(query);

        Assert.True(expected.Count > 30);
        Assert.Equal(expected.Count, result.TotalCount);
        Assert.Equal(expected.Skip(20).Take(10).Select(r => r.Id), result.Items.Select(r => r.Id));
    }

    [Fact]
    public async Task Role_filter_ignores_case()
    {
        var rows = await ReadAllPages(new CharacterQuery { Role = "PILOT" });
        Assert.NotEmpty(rows);
        Assert.All(rows, r => Assert.Equal("Pilot", r.Role));
    }

    [Fact]
    public async Task Lookups_feed_the_filter_dropdowns()
    {
        Assert.Equal(30, (await Repo.GetSpeciesAsync()).Count);
        Assert.Equal(80, (await Repo.GetPlanetsAsync()).Count);
        Assert.Equal(7, (await Repo.GetAffiliationsAsync()).Count);
        Assert.Equal(15, (await Repo.GetRolesAsync()).Count);
    }
}
