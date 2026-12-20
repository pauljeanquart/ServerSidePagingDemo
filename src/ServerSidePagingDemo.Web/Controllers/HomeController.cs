using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ServerSidePagingDemo.Data;
using ServerSidePagingDemo.Web.Models;

namespace ServerSidePagingDemo.Web.Controllers;

public class HomeController(CharacterRepository repository) : Controller
{
    /// <summary>
    /// The one page of the app. Everything about the table comes from the query string
    /// (search, speciesId, homeworldId, affiliation, role, sort, dir, page, pageSize),
    /// so any view of it can be bookmarked or shared.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CharacterQuery query, CancellationToken ct)
    {
        var normalized = query.Normalize();
        var result = await repository.GetPageAsync(normalized, ct);

        var model = new HomeIndexViewModel
        {
            Query = normalized,
            Result = result,
            UnfilteredTotal = await repository.CountAllAsync(ct),
            Species = await repository.GetSpeciesAsync(ct),
            Planets = await repository.GetPlanetsAsync(ct),
            Affiliations = await repository.GetAffiliationsAsync(ct),
            Roles = await repository.GetRolesAsync(ct),
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
