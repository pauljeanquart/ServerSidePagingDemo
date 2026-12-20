using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using ServerSidePagingDemo.Data;
using ServerSidePagingDemo.Data.Models;
using ServerSidePagingDemo.Web.Models;

namespace ServerSidePagingDemo.Tests;

public sealed class WebFactory : WebApplicationFactory<Program>
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "ssp-web-" + Guid.NewGuid().ToString("N"));

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder) =>
        builder.UseSetting("Database:Path", Path.Combine(_dir, "web.db"));

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        try { Directory.Delete(_dir, recursive: true); } catch (IOException) { }
    }
}

public class HomePageTests(WebFactory factory) : IClassFixture<WebFactory>
{
    private readonly HttpClient _client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    [Fact]
    public async Task Home_page_shows_the_first_page()
    {
        var html = await _client.GetStringAsync("/");
        Assert.Contains("Showing 1–25 of 1,000 characters", html);
        Assert.Contains("aria-sort=\"ascending\"", html);
    }

    [Fact]
    public async Task Query_string_drives_sort_page_and_filters()
    {
        var html = await _client.GetStringAsync("/?role=Pilot&sort=bounty&dir=desc&pageSize=10&page=2");
        Assert.Contains("Showing 11–20 of", html);
        Assert.Contains("(filtered from 1,000)", html);
        Assert.Contains("aria-sort=\"descending\"", html);
    }

    [Fact]
    public async Task Bad_query_values_still_render()
    {
        var response = await _client.GetAsync("/?sort=x%27%3B--&dir=up&page=-1&pageSize=3&speciesId=abc");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Showing 1–25 of 1,000 characters", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task No_matches_says_so()
    {
        var html = await _client.GetStringAsync("/?search=zzzzzz");
        Assert.Contains("No characters match these filters.", html);
    }
}

public class HomeIndexViewModelTests
{
    private static HomeIndexViewModel Model(CharacterQuery q, int total = 1000) => new()
    {
        Query = q.Normalize(),
        Result = new PagedResult<CharacterRow>([], total, q.Normalize().Page, q.Normalize().PageSize),
        UnfilteredTotal = 1000,
        Species = [], Planets = [], Affiliations = [], Roles = [],
    };

    [Fact]
    public void Default_state_makes_an_empty_query_string()
    {
        Assert.Empty(Model(new CharacterQuery()).RouteValues());
    }

    [Fact]
    public void Clicking_the_current_sort_column_flips_direction_and_resets_page()
    {
        var m = Model(new CharacterQuery { Sort = "age", Page = 4, Role = "Pilot" });
        var values = m.SortRouteValues("age");
        Assert.Equal("age", values["sort"]);
        Assert.Equal("desc", values["dir"]);
        Assert.Equal("Pilot", values["role"]);
        Assert.False(values.ContainsKey("page"));
    }

    [Fact]
    public void Clicking_a_new_column_sorts_it_ascending()
    {
        var values = Model(new CharacterQuery { Sort = "age", Dir = "desc" }).SortRouteValues("species");
        Assert.Equal("species", values["sort"]);
        Assert.False(values.ContainsKey("dir"));
    }

    [Fact]
    public void Pager_shows_ends_and_a_window_with_gaps()
    {
        var m = Model(new CharacterQuery { Page = 20 });
        Assert.Equal(new int?[] { 1, null, 18, 19, 20, 21, 22, null, 40 }, m.PagerPages());
    }
}
