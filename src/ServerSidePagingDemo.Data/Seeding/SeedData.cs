using ServerSidePagingDemo.Data.Models;

namespace ServerSidePagingDemo.Data.Seeding;

/// <summary>
/// Builds the demo galaxy: 30 species, 80 planets, 150 ships and 1000 characters.
/// Every name is made up from syllables; the same seed always gives the same data.
/// </summary>
public static class SeedData
{
    public const int DefaultSeed = 1977_2026;
    public const int CharacterCount = 1000;
    public const int PlanetCount = 80;
    public const int ShipCount = 150;

    public sealed record Galaxy(
        IReadOnlyList<Species> Species,
        IReadOnlyList<Planet> Planets,
        IReadOnlyList<Ship> Ships,
        IReadOnlyList<Character> Characters);

    private static readonly (string Name, string Classification)[] SpeciesList =
    [
        ("Vorrani", "Mammalian"), ("Kethari", "Reptilian"), ("Ossuvian", "Avian"), ("Thrennic", "Insectoid"),
        ("Malvori", "Mammalian"), ("Quillith", "Amphibian"), ("Zarnoth", "Reptilian"), ("Elsari", "Humanoid"),
        ("Brakkan", "Mammalian"), ("Ulmeri", "Aquatic"), ("Seravine", "Humanoid"), ("Drovask", "Insectoid"),
        ("Phyrrin", "Avian"), ("Gollundi", "Mammalian"), ("Nethrax", "Crystalline"), ("Ivorrel", "Humanoid"),
        ("Tazmuri", "Reptilian"), ("Ophelline", "Aquatic"), ("Kroovan", "Mammalian"), ("Xelthian", "Energy-based"),
        ("Humari", "Humanoid"), ("Bralgo", "Amphibian"), ("Syrrith", "Reptilian"), ("Vantoli", "Avian"),
        ("Moraquin", "Aquatic"), ("Treshka", "Insectoid"), ("Quorvai", "Crystalline"), ("Lunethi", "Humanoid"),
        ("Pellamar", "Mammalian"), ("Cindrali", "Energy-based"),
    ];

    private static readonly string[] Sectors =
    [
        "Ashen Reach", "Coreward Expanse", "Veilmark Nebula", "Drift Belt", "Halcyon Cluster",
        "Sable Frontier", "Thalos Verge", "Ember Spiral", "Hollow Marches", "Glimmer Shoals",
    ];

    private static readonly string[] Climates =
    [
        "Desert", "Frozen", "Jungle", "Ocean", "Volcanic", "City-world", "Swamp", "Gas giant moon", "Grassland", "Tundra",
    ];

    private static readonly string[] ShipClasses =
    [
        "Light freighter", "Starfighter", "Interceptor", "Corvette", "Frigate", "Shuttle",
        "Gunship", "Courier", "Heavy cruiser", "Scout skiff", "Bulk hauler", "Yacht",
    ];

    private static readonly string[] Affiliations =
    [
        "Free Worlds Alliance", "Iron Dominion", "Smugglers' Syndicate", "Frontier Guild",
        "Order of the Veil", "Merchant Consortium", "Independent",
    ];

    private static readonly string[] Roles =
    [
        "Pilot", "Smuggler", "Bounty hunter", "Mercenary", "Diplomat", "Mechanic", "Scout",
        "Commander", "Medic", "Navigator", "Spy", "Trader", "Mystic", "Gunner", "Engineer",
    ];

    private static readonly string[] FirstStarts =
    [
        "Ka", "Vel", "Tor", "Ry", "Ze", "Mor", "Ny", "Sa", "Dax", "Kor", "Ilo", "Bre", "Jax", "Fen", "Ori",
        "Thal", "Va", "Quin", "Ser", "Tes", "Gar", "Lyr", "Cas", "Ema", "Rho", "Zan", "Wyl", "Hal", "Pyr", "Ux",
    ];

    private static readonly string[] FirstEnds =
    [
        "el", "an", "ra", "ix", "is", "en", "ya", "on", "ek", "ia", "ar", "os", "un", "ith", "ae", "or", "ina", "ex",
    ];

    private static readonly string[] LastStarts =
    [
        "Vor", "Kess", "Drae", "Mal", "Thor", "Sky", "Ash", "Rinn", "Zar", "Oph", "Brann", "Hex", "Quarr", "Stel",
        "Mar", "Cor", "Vant", "Tull", "Graev", "Nox", "Irr", "Selv", "Krag", "Ulth", "Dorr",
    ];

    private static readonly string[] LastEnds =
    [
        "rin", "ane", "ovik", "ara", "uun", "ett", "ion", "ax", "dris", "mont", "ella", "orr", "vane", "isk", "ward", "ula",
    ];

    private static readonly string[] PlanetStarts =
    [
        "Thes", "Vey", "Kor", "Ul", "Bran", "Ast", "Myr", "Ze", "Cal", "Dro", "Ish", "Pel", "Rav", "Sol", "Tyr", "Xan", "Ob", "Nar",
    ];

    private static readonly string[] PlanetMiddles = ["a", "o", "i", "ae", "u", "e", ""];

    private static readonly string[] PlanetEnds =
    [
        "ra", "lis", "thon", "mar", "dos", "vex", "nia", "rok", "sun", "tis", "ven", "gard", "phae", "lum",
    ];

    private static readonly string[] PlanetSuffixes = ["", "", "", "", " Prime", " Minor", " II", " IV", " VII"];

    private static readonly string[] ShipAdjectives =
    [
        "Crimson", "Silent", "Wandering", "Iron", "Gilded", "Restless", "Hollow", "Ashen", "Lucky", "Distant",
        "Brazen", "Midnight", "Shattered", "Swift", "Patient", "Burning", "Frozen", "Errant", "Copper", "Velvet",
    ];

    private static readonly string[] ShipNouns =
    [
        "Comet", "Wanderer", "Talon", "Lantern", "Harbinger", "Kestrel", "Gambit", "Drifter", "Ember", "Vow",
        "Mariner", "Spindle", "Promise", "Hound", "Requiem", "Sparrow", "Anvil", "Mirage", "Quarrel", "Tide",
    ];

    /// <summary>
    /// Names from a certain famous space saga. The generator should never make these,
    /// but they are checked so the demo stays clear of them.
    /// </summary>
    public static readonly IReadOnlySet<string> AvoidedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "Luke", "Leia", "Han", "Anakin", "Vader", "Yoda", "Obi", "Kenobi", "Chewbacca", "Lando", "Padme", "Rey",
        "Kylo", "Finn", "Poe", "Mace", "Windu", "Dooku", "Palpatine", "Jabba", "Boba", "Fett", "Jango", "Ahsoka",
        "Tatooine", "Hoth", "Endor", "Naboo", "Coruscant", "Dagobah", "Alderaan", "Kashyyyk", "Mustafar", "Kamino",
        "Jakku", "Bespin", "Geonosis", "Kessel", "Wookiee", "Ewok", "Hutt", "Jawa", "Rodian", "Twilek", "Sith", "Jedi",
        "Falcon", "Skywalker", "Solo", "Organa", "Amidala", "Tarkin", "Mandalore", "Ackbar", "Lars",
    };

    public static Galaxy Generate(int seed = DefaultSeed)
    {
        var rng = new Random(seed);

        var species = SpeciesList
            .Select((s, i) => new Species { Id = i + 1, Name = s.Name, Classification = s.Classification })
            .ToList();

        var planetNames = UniqueNames(rng, PlanetCount, r =>
            Pick(r, PlanetStarts) + Pick(r, PlanetMiddles) + Pick(r, PlanetEnds) + Pick(r, PlanetSuffixes));
        var planets = planetNames
            .Select((name, i) => new Planet
            {
                Id = i + 1,
                Name = name,
                Sector = Pick(rng, Sectors),
                Climate = Pick(rng, Climates),
            })
            .ToList();

        var shipNames = UniqueNames(rng, ShipCount, r => $"{Pick(r, ShipAdjectives)} {Pick(r, ShipNouns)}");
        var ships = shipNames
            .Select((name, i) => new Ship { Id = i + 1, Name = name, ShipClass = Pick(rng, ShipClasses) })
            .ToList();

        var characterNames = UniqueNames(rng, CharacterCount, r =>
            $"{Pick(r, FirstStarts)}{Pick(r, FirstEnds)} {Pick(r, LastStarts)}{Pick(r, LastEnds)}");

        var characters = new List<Character>(CharacterCount);
        for (var i = 0; i < CharacterCount; i++)
        {
            var role = Pick(rng, Roles);
            var affiliation = Pick(rng, Affiliations);
            var wanted = role is "Smuggler" or "Bounty hunter" or "Mercenary" or "Spy" ? 0.6 : 0.15;
            characters.Add(new Character
            {
                Id = i + 1,
                Name = characterNames[i],
                SpeciesId = rng.Next(1, species.Count + 1),
                HomeworldId = rng.Next(1, planets.Count + 1),
                // About a quarter of the characters have no ship of their own.
                ShipId = rng.NextDouble() < 0.25 ? null : rng.Next(1, ships.Count + 1),
                Affiliation = affiliation,
                Role = role,
                Age = rng.NextDouble() < 0.1 ? rng.Next(120, 400) : rng.Next(16, 90),
                Bounty = rng.NextDouble() < wanted ? rng.Next(1, 200) * 500 : 0,
            });
        }

        return new Galaxy(species, planets, ships, characters);
    }

    private static T Pick<T>(Random rng, IReadOnlyList<T> items) => items[rng.Next(items.Count)];

    private static List<string> UniqueNames(Random rng, int count, Func<Random, string> make)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var names = new List<string>(count);
        var attempts = 0;
        while (names.Count < count)
        {
            if (++attempts > count * 200)
            {
                throw new InvalidOperationException($"Could not make {count} unique names.");
            }

            var name = make(rng);
            if (IsAvoided(name) || !seen.Add(name))
            {
                continue;
            }

            names.Add(name);
        }

        return names;
    }

    public static bool IsAvoided(string name) =>
        name.Split([' ', '-', '\''], StringSplitOptions.RemoveEmptyEntries).Any(AvoidedNames.Contains);
}
