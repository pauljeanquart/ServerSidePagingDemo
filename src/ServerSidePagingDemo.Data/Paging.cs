namespace ServerSidePagingDemo.Data;

/// <summary>A page of results plus the numbers a pager needs.</summary>
public sealed class PagedResult<T>
{
    public PagedResult(IReadOnlyList<T> items, int totalCount, int page, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        Page = page;
        PageSize = pageSize;
    }

    public IReadOnlyList<T> Items { get; }
    public int TotalCount { get; }
    public int Page { get; }
    public int PageSize { get; }
    public int TotalPages => TotalCount == 0 ? 1 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
    public int FirstItemNumber => TotalCount == 0 ? 0 : (Page - 1) * PageSize + 1;
    public int LastItemNumber => Math.Min(Page * PageSize, TotalCount);
}

/// <summary>
/// Everything the home table can be asked for. Bound straight from the query string,
/// so every value is untrusted until <see cref="Normalize"/> has run.
/// </summary>
public sealed class CharacterQuery
{
    public const int DefaultPageSize = 25;
    public const string DefaultSort = "name";
    public static readonly IReadOnlyList<int> AllowedPageSizes = [10, 25, 50, 100];

    /// <summary>Sort keys the UI may ask for, mapped to the SQL they sort by. Nothing else reaches ORDER BY.</summary>
    public static readonly IReadOnlyDictionary<string, string> SortColumns =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = "c.Name COLLATE NOCASE",
            ["species"] = "sp.Name COLLATE NOCASE",
            ["homeworld"] = "p.Name COLLATE NOCASE",
            ["sector"] = "p.Sector COLLATE NOCASE",
            ["ship"] = "sh.Name COLLATE NOCASE",
            ["affiliation"] = "c.Affiliation COLLATE NOCASE",
            ["role"] = "c.Role COLLATE NOCASE",
            ["age"] = "c.Age",
            ["bounty"] = "c.Bounty",
        };

    public string? Search { get; set; }
    public int? SpeciesId { get; set; }
    public int? HomeworldId { get; set; }
    public string? Affiliation { get; set; }
    public string? Role { get; set; }
    public string? Sort { get; set; } = DefaultSort;
    public string? Dir { get; set; } = "asc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = DefaultPageSize;

    public bool Descending => string.Equals(Dir, "desc", StringComparison.OrdinalIgnoreCase);

    /// <summary>Returns a copy with blanks removed, unknown sorts and page sizes replaced by defaults, and the page at least 1.</summary>
    public CharacterQuery Normalize()
    {
        static string? Clean(string? s)
        {
            var t = s?.Trim();
            return string.IsNullOrEmpty(t) ? null : (t.Length > 100 ? t[..100] : t);
        }

        var sort = Sort?.Trim().ToLowerInvariant();
        return new CharacterQuery
        {
            Search = Clean(Search),
            SpeciesId = SpeciesId is > 0 ? SpeciesId : null,
            HomeworldId = HomeworldId is > 0 ? HomeworldId : null,
            Affiliation = Clean(Affiliation),
            Role = Clean(Role),
            Sort = sort is not null && SortColumns.ContainsKey(sort) ? sort : DefaultSort,
            Dir = Descending ? "desc" : "asc",
            Page = Math.Max(1, Page),
            PageSize = AllowedPageSizes.Contains(PageSize) ? PageSize : DefaultPageSize,
        };
    }

    public CharacterQuery Clone() => (CharacterQuery)MemberwiseClone();
}
