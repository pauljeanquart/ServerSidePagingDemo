using Dapper;
using ServerSidePagingDemo.Data.Seeding;

namespace ServerSidePagingDemo.Data;

/// <summary>Creates the schema if it is missing and seeds the test data if the tables are empty.</summary>
public static class DatabaseInitializer
{
    private const string Schema = """
        CREATE TABLE IF NOT EXISTS Species (
            Id             INTEGER PRIMARY KEY,
            Name           TEXT    NOT NULL UNIQUE,
            Classification TEXT    NOT NULL
        );
        CREATE TABLE IF NOT EXISTS Planets (
            Id      INTEGER PRIMARY KEY,
            Name    TEXT    NOT NULL UNIQUE,
            Sector  TEXT    NOT NULL,
            Climate TEXT    NOT NULL
        );
        CREATE TABLE IF NOT EXISTS Ships (
            Id        INTEGER PRIMARY KEY,
            Name      TEXT    NOT NULL UNIQUE,
            ShipClass TEXT    NOT NULL
        );
        CREATE TABLE IF NOT EXISTS Characters (
            Id          INTEGER PRIMARY KEY,
            Name        TEXT    NOT NULL,
            SpeciesId   INTEGER NOT NULL REFERENCES Species(Id),
            HomeworldId INTEGER NOT NULL REFERENCES Planets(Id),
            ShipId      INTEGER NULL     REFERENCES Ships(Id),
            Affiliation TEXT    NOT NULL,
            Role        TEXT    NOT NULL,
            Age         INTEGER NOT NULL,
            Bounty      INTEGER NOT NULL
        );
        CREATE INDEX IF NOT EXISTS IX_Characters_Name        ON Characters(Name COLLATE NOCASE);
        CREATE INDEX IF NOT EXISTS IX_Characters_SpeciesId   ON Characters(SpeciesId);
        CREATE INDEX IF NOT EXISTS IX_Characters_HomeworldId ON Characters(HomeworldId);
        CREATE INDEX IF NOT EXISTS IX_Characters_Affiliation ON Characters(Affiliation);
        CREATE INDEX IF NOT EXISTS IX_Characters_Role        ON Characters(Role);
        CREATE INDEX IF NOT EXISTS IX_Characters_Age         ON Characters(Age);
        CREATE INDEX IF NOT EXISTS IX_Characters_Bounty      ON Characters(Bounty);
        """;

    public static void Initialize(SqliteConnectionFactory factory, int seed = SeedData.DefaultSeed)
    {
        var directory = Path.GetDirectoryName(factory.DatabasePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var connection = factory.Open();
        connection.Execute("PRAGMA journal_mode = WAL;");
        connection.Execute(Schema);

        if (connection.ExecuteScalar<long>("SELECT COUNT(*) FROM Characters") > 0)
        {
            return;
        }

        var data = SeedData.Generate(seed);
        using var tx = connection.BeginTransaction();
        connection.Execute("INSERT INTO Species (Id, Name, Classification) VALUES (@Id, @Name, @Classification)", data.Species, tx);
        connection.Execute("INSERT INTO Planets (Id, Name, Sector, Climate) VALUES (@Id, @Name, @Sector, @Climate)", data.Planets, tx);
        connection.Execute("INSERT INTO Ships (Id, Name, ShipClass) VALUES (@Id, @Name, @ShipClass)", data.Ships, tx);
        connection.Execute(
            """
            INSERT INTO Characters (Id, Name, SpeciesId, HomeworldId, ShipId, Affiliation, Role, Age, Bounty)
            VALUES (@Id, @Name, @SpeciesId, @HomeworldId, @ShipId, @Affiliation, @Role, @Age, @Bounty)
            """,
            data.Characters, tx);
        tx.Commit();
    }
}
