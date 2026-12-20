# Server-side paging demo

An ASP.NET Core MVC app on .NET 10 with one page: a table of 1,000 characters from a made-up
space-saga galaxy, with **server-side paging, sorting and filtering**. The data lives in SQLite and is
read with Dapper. Every name in the data is invented.

## Run it

```bash
dotnet run --project src/ServerSidePagingDemo.Web
```

Then open http://localhost:5173 (or https://localhost:7262 with the `https` launch profile).

The first start creates `src/ServerSidePagingDemo.Web/App_Data/galaxy.db` and loads the test data.
Delete that folder to start fresh. Set `Database:Path` in `appsettings.json` to put the file elsewhere.

## Run the tests

```bash
dotnet test ServerSidePagingDemo.slnx
```

## What the table does

| Feature | How |
| --- | --- |
| Paging | `LIMIT @Limit OFFSET @Offset`, with a separate `COUNT(*)` using the same `WHERE`. Page sizes 10, 25, 50, 100. A page past the end shows the last page. |
| Sorting | Click a column header; click again to reverse. The sort key is looked up in a fixed list (`CharacterQuery.SortColumns`), so only known columns ever reach `ORDER BY`. Ties break on `Id` so pages never overlap. |
| Filtering | Free-text search over name, species, homeworld and ship (`LIKE`, with `%` and `_` escaped), plus species, homeworld, affiliation and role dropdowns. Every value is a Dapper parameter. |
| Shareable links | All state is in the query string, e.g. `/?role=Pilot&sort=bounty&dir=desc&page=2&pageSize=50`. Defaults are left out of links. |

## Data

Created by `SeedData.Generate`, with a fixed seed so every run gets the same galaxy:

- 30 species
- 80 planets in 10 sectors
- 150 ships
- 1,000 characters, each with a species, homeworld, optional ship, affiliation, role, age and bounty

## Layout

```
ServerSidePagingDemo.slnx
src/
  ServerSidePagingDemo.Data/   SQLite schema, seed data, CharacterQuery, CharacterRepository (Dapper)
  ServerSidePagingDemo.Web/    MVC app: HomeController, HomeIndexViewModel, Views/Home/Index.cshtml
tests/
  ServerSidePagingDemo.Tests/  xUnit tests for the query rules, repository, seed data and home page
```
