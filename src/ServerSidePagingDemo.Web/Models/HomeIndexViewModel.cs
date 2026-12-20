using ServerSidePagingDemo.Data;
using ServerSidePagingDemo.Data.Models;

namespace ServerSidePagingDemo.Web.Models;

public sealed class HomeIndexViewModel
{
    public required CharacterQuery Query { get; init; }
    public required PagedResult<CharacterRow> Result { get; init; }
    public required int UnfilteredTotal { get; init; }
    public required IReadOnlyList<LookupItem> Species { get; init; }
    public required IReadOnlyList<LookupItem> Planets { get; init; }
    public required IReadOnlyList<string> Affiliations { get; init; }
    public required IReadOnlyList<string> Roles { get; init; }

    public bool IsFiltered =>
        Query.Search is not null || Query.SpeciesId is not null || Query.HomeworldId is not null
        || Query.Affiliation is not null || Query.Role is not null;

    /// <summary>
    /// Query-string values for a link that keeps the current state but changes some of it.
    /// Defaults are left out so the address stays short and easy to share.
    /// </summary>
    public Dictionary<string, string> RouteValues(Action<CharacterQuery>? change = null)
    {
        var q = Query.Clone();
        q.Page = Result.Page;
        change?.Invoke(q);
        return ToRouteValues(q);
    }

    public static Dictionary<string, string> ToRouteValues(CharacterQuery q)
    {
        var values = new Dictionary<string, string>();
        if (q.Search is { } search) values["search"] = search;
        if (q.SpeciesId is { } speciesId) values["speciesId"] = speciesId.ToString();
        if (q.HomeworldId is { } homeworldId) values["homeworldId"] = homeworldId.ToString();
        if (q.Affiliation is { } affiliation) values["affiliation"] = affiliation;
        if (q.Role is { } role) values["role"] = role;
        if (!string.Equals(q.Sort, CharacterQuery.DefaultSort, StringComparison.OrdinalIgnoreCase)) values["sort"] = q.Sort!;
        if (q.Descending) values["dir"] = "desc";
        if (q.Page > 1) values["page"] = q.Page.ToString();
        if (q.PageSize != CharacterQuery.DefaultPageSize) values["pageSize"] = q.PageSize.ToString();
        return values;
    }

    /// <summary>Link for a column header: the same column flips direction, a new column starts ascending. Both go back to page 1.</summary>
    public Dictionary<string, string> SortRouteValues(string column) => RouteValues(q =>
    {
        var same = string.Equals(q.Sort, column, StringComparison.OrdinalIgnoreCase);
        q.Dir = same && !q.Descending ? "desc" : "asc";
        q.Sort = column;
        q.Page = 1;
    });

    public Dictionary<string, string> PageRouteValues(int page) => RouteValues(q => q.Page = page);

    public string SortIndicator(string column) =>
        !string.Equals(Query.Sort, column, StringComparison.OrdinalIgnoreCase) ? "" : Query.Descending ? "▼" : "▲";

    public string AriaSort(string column) =>
        !string.Equals(Query.Sort, column, StringComparison.OrdinalIgnoreCase) ? "none" : Query.Descending ? "descending" : "ascending";

    /// <summary>Page numbers to show in the pager: a window around the current page, with gaps marked as null.</summary>
    public IReadOnlyList<int?> PagerPages(int window = 2)
    {
        var total = Result.TotalPages;
        var current = Result.Page;
        var pages = new SortedSet<int> { 1, total };
        for (var p = current - window; p <= current + window; p++)
        {
            if (p >= 1 && p <= total) pages.Add(p);
        }

        var list = new List<int?>();
        int? previous = null;
        foreach (var p in pages)
        {
            if (previous is not null && p - previous > 1) list.Add(null);
            list.Add(p);
            previous = p;
        }

        return list;
    }
}
