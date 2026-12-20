namespace ServerSidePagingDemo.Data.Models;

public sealed class Species
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Classification { get; set; } = "";
}

public sealed class Planet
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Sector { get; set; } = "";
    public string Climate { get; set; } = "";
}

public sealed class Ship
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string ShipClass { get; set; } = "";
}

public sealed class Character
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int SpeciesId { get; set; }
    public int HomeworldId { get; set; }
    public int? ShipId { get; set; }
    public string Affiliation { get; set; } = "";
    public string Role { get; set; } = "";
    public int Age { get; set; }
    public int Bounty { get; set; }
}

/// <summary>One row of the home page table: a character joined to its species, homeworld and ship.</summary>
public sealed class CharacterRow
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Species { get; set; } = "";
    public string Homeworld { get; set; } = "";
    public string Sector { get; set; } = "";
    public string? Ship { get; set; }
    public string? ShipClass { get; set; }
    public string Affiliation { get; set; } = "";
    public string Role { get; set; } = "";
    public int Age { get; set; }
    public int Bounty { get; set; }
}

public sealed record LookupItem(int Id, string Name);
