using ServerSidePagingDemo.Data;

namespace ServerSidePagingDemo.Tests;

/// <summary>One seeded SQLite file in the temp folder, shared by the tests in a class.</summary>
public sealed class DatabaseFixture : IDisposable
{
    public DatabaseFixture()
    {
        Directory = Path.Combine(Path.GetTempPath(), "ssp-tests-" + Guid.NewGuid().ToString("N"));
        Factory = new SqliteConnectionFactory(Path.Combine(Directory, "test.db"));
        DatabaseInitializer.Initialize(Factory);
        Repository = new CharacterRepository(Factory);
    }

    public string Directory { get; }
    public SqliteConnectionFactory Factory { get; }
    public CharacterRepository Repository { get; }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        try { System.IO.Directory.Delete(Directory, recursive: true); } catch (IOException) { }
    }
}
