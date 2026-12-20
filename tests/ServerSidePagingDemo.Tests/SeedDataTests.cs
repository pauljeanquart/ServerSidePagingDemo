using Dapper;
using ServerSidePagingDemo.Data;
using ServerSidePagingDemo.Data.Seeding;

namespace ServerSidePagingDemo.Tests;

public class SeedDataTests(DatabaseFixture db) : IClassFixture<DatabaseFixture>
{
    [Fact]
    public void Seed_loads_about_a_thousand_characters_and_their_lookups()
    {
        using var c = db.Factory.Open();
        Assert.Equal(1000, c.ExecuteScalar<int>("SELECT COUNT(*) FROM Characters"));
        Assert.Equal(30, c.ExecuteScalar<int>("SELECT COUNT(*) FROM Species"));
        Assert.Equal(80, c.ExecuteScalar<int>("SELECT COUNT(*) FROM Planets"));
        Assert.Equal(150, c.ExecuteScalar<int>("SELECT COUNT(*) FROM Ships"));
    }

    [Fact]
    public void Same_seed_gives_the_same_galaxy()
    {
        var a = SeedData.Generate();
        var b = SeedData.Generate();
        Assert.Equal(a.Characters.Select(x => (x.Name, x.SpeciesId, x.ShipId, x.Bounty)),
                     b.Characters.Select(x => (x.Name, x.SpeciesId, x.ShipId, x.Bounty)));
        Assert.Equal(a.Planets.Select(p => p.Name), b.Planets.Select(p => p.Name));
    }

    [Fact]
    public void Names_are_unique_and_avoid_the_famous_saga()
    {
        var g = SeedData.Generate();
        var all = g.Characters.Select(x => x.Name)
            .Concat(g.Planets.Select(p => p.Name))
            .Concat(g.Ships.Select(s => s.Name))
            .Concat(g.Species.Select(s => s.Name))
            .ToList();

        Assert.DoesNotContain(all, SeedData.IsAvoided);
        Assert.Equal(g.Characters.Count, g.Characters.Select(x => x.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.Equal(g.Planets.Count, g.Planets.Select(x => x.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.Equal(g.Ships.Count, g.Ships.Select(x => x.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Fact]
    public void Initializing_twice_does_not_seed_twice()
    {
        DatabaseInitializer.Initialize(db.Factory);
        using var c = db.Factory.Open();
        Assert.Equal(1000, c.ExecuteScalar<int>("SELECT COUNT(*) FROM Characters"));
    }
}
