using System.Text;
using Dapper;
using ServerSidePagingDemo.Data.Models;

namespace ServerSidePagingDemo.Data;

/// <summary>
/// Reads the character table one page at a time. Filtering, sorting and paging all happen in SQLite:
/// filters become parameterised WHERE clauses, the sort key is looked up in a fixed list of columns,
/// and LIMIT/OFFSET take only the rows on the requested page.
/// </summary>
public sealed class CharacterRepository(SqliteConnectionFactory factory)
{
    private const string FromClause = """
        FROM Characters c
        JOIN Species sp ON sp.Id = c.SpeciesId
        JOIN Planets p  ON p.Id  = c.HomeworldId
        LEFT JOIN Ships sh ON sh.Id = c.ShipId
        """;

    private const string SelectColumns = """
        SELECT c.Id, c.Name, sp.Name AS Species, p.Name AS Homeworld, p.Sector,
               sh.Name AS Ship, sh.ShipClass, c.Affiliation, c.Role, c.Age, c.Bounty
        """;

    public async Task<PagedResult<CharacterRow>> GetPageAsync(CharacterQuery request, CancellationToken ct = default)
    {
        var query = request.Normalize();
        var (where, parameters) = BuildWhere(query);
        var direction = query.Descending ? "DESC" : "ASC";
        var orderBy = $"{CharacterQuery.SortColumns[query.Sort!]} {direction}, c.Id {direction}";

        using var connection = factory.Open();

        var total = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition($"SELECT COUNT(*) {FromClause} {where}", parameters, cancellationToken: ct));

        // Asking for a page past the end shows the last page instead of an empty table.
        var totalPages = total == 0 ? 1 : (int)Math.Ceiling(total / (double)query.PageSize);
        var page = Math.Min(query.Page, totalPages);

        parameters.Add("Limit", query.PageSize);
        parameters.Add("Offset", (page - 1) * query.PageSize);

        var rows = await connection.QueryAsync<CharacterRow>(new CommandDefinition(
            $"{SelectColumns} {FromClause} {where} ORDER BY {orderBy} LIMIT @Limit OFFSET @Offset",
            parameters, cancellationToken: ct));

        return new PagedResult<CharacterRow>(rows.AsList(), total, page, query.PageSize);
    }

    public async Task<int> CountAllAsync(CancellationToken ct = default)
    {
        using var connection = factory.Open();
        return await connection.ExecuteScalarAsync<int>(new CommandDefinition("SELECT COUNT(*) FROM Characters", cancellationToken: ct));
    }

    public async Task<IReadOnlyList<LookupItem>> GetSpeciesAsync(CancellationToken ct = default)
    {
        using var connection = factory.Open();
        var rows = await connection.QueryAsync<(long Id, string Name)>(
            new CommandDefinition("SELECT Id, Name FROM Species ORDER BY Name COLLATE NOCASE", cancellationToken: ct));
        return rows.Select(r => new LookupItem((int)r.Id, r.Name)).ToList();
    }

    public async Task<IReadOnlyList<LookupItem>> GetPlanetsAsync(CancellationToken ct = default)
    {
        using var connection = factory.Open();
        var rows = await connection.QueryAsync<(long Id, string Name)>(
            new CommandDefinition("SELECT Id, Name FROM Planets ORDER BY Name COLLATE NOCASE", cancellationToken: ct));
        return rows.Select(r => new LookupItem((int)r.Id, r.Name)).ToList();
    }

    public Task<IReadOnlyList<string>> GetAffiliationsAsync(CancellationToken ct = default) =>
        DistinctAsync("Affiliation", ct);

    public Task<IReadOnlyList<string>> GetRolesAsync(CancellationToken ct = default) =>
        DistinctAsync("Role", ct);

    private async Task<IReadOnlyList<string>> DistinctAsync(string column, CancellationToken ct)
    {
        // column is only ever one of the two constants above.
        using var connection = factory.Open();
        var rows = await connection.QueryAsync<string>(new CommandDefinition(
            $"SELECT DISTINCT {column} FROM Characters ORDER BY {column} COLLATE NOCASE", cancellationToken: ct));
        return rows.AsList();
    }

    internal static (string Where, DynamicParameters Parameters) BuildWhere(CharacterQuery query)
    {
        var clauses = new List<string>();
        var parameters = new DynamicParameters();

        if (query.Search is { } search)
        {
            // Escape LIKE wildcards so a typed % or _ matches literally.
            var pattern = "%" + search.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_") + "%";
            clauses.Add("""
                (c.Name LIKE @Search ESCAPE '\' OR sp.Name LIKE @Search ESCAPE '\'
                 OR p.Name LIKE @Search ESCAPE '\' OR sh.Name LIKE @Search ESCAPE '\')
                """);
            parameters.Add("Search", pattern);
        }

        if (query.SpeciesId is { } speciesId)
        {
            clauses.Add("c.SpeciesId = @SpeciesId");
            parameters.Add("SpeciesId", speciesId);
        }

        if (query.HomeworldId is { } homeworldId)
        {
            clauses.Add("c.HomeworldId = @HomeworldId");
            parameters.Add("HomeworldId", homeworldId);
        }

        if (query.Affiliation is { } affiliation)
        {
            clauses.Add("c.Affiliation = @Affiliation COLLATE NOCASE");
            parameters.Add("Affiliation", affiliation);
        }

        if (query.Role is { } role)
        {
            clauses.Add("c.Role = @Role COLLATE NOCASE");
            parameters.Add("Role", role);
        }

        if (clauses.Count == 0)
        {
            return ("", parameters);
        }

        var sb = new StringBuilder("WHERE ");
        sb.AppendJoin(" AND ", clauses);
        return (sb.ToString(), parameters);
    }
}
