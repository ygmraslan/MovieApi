# MovieApi

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)
![EF Core 9](https://img.shields.io/badge/EF_Core-9.0-512BD4)
![MediatR](https://img.shields.io/badge/MediatR-12.4-2A9D8F)
![SQL Server](https://img.shields.io/badge/SQL_Server-LocalDB-CC2927)

A movie catalogue REST API built with ASP.NET Core 9. It shows the CQRS pattern in two ways side by side: with hand-written handlers and with MediatR.

![Swagger UI](docs/images/swagger.png)

## Features

- Movies with a category, tags and cast members
- Movie search by title, category, tag, cast member and minimum rating, with paging
- User reviews that are published only after approval, and an average user rating per movie
- Input validation and consistent error answers in the `ProblemDetails` format (`400`, `404`, `409`)
- Interactive documentation with Swagger

## Architecture

```mermaid
flowchart LR
    Web[MovieApi.WebApi] --> App[MovieApi.Application]
    App --> Per[MovieApi.Persistance]
    Per --> Dom[MovieApi.Domain]
    App --> Dom
    Per --> DB[(SQL Server)]
```

| Project | Responsibility |
|---|---|
| `MovieApi.Domain` | Entities |
| `MovieApi.Persistance` | EF Core context, migrations and sample data |
| `MovieApi.Application` | Commands, queries, handlers and results |
| `MovieApi.WebApi` | Controllers and error handling |

Reads and writes are separate in both styles:

| Style | Used for | How a request reaches its handler |
|---|---|---|
| CQRS with own handlers | Movies, Categories | The controller calls the handler directly |
| CQRS with MediatR | Tags, Casts, Reviews | The controller sends a request, MediatR finds the handler |

### Data model

```mermaid
erDiagram
    CATEGORY |o--o{ MOVIE : contains
    MOVIE ||--o{ REVIEW : receives
    MOVIE }o--o{ TAG : "is marked with"
    MOVIE }o--o{ CAST : features
```

## Endpoints

| Resource | Read | Write |
|---|---|---|
| Movies | `GET /api/Movies`<br>`GET /api/Movies/GetMovie?id=1`<br>`GET /api/Movies/SearchMovie?title=orbit&minRating=7&page=1` | `POST` `PUT` `/api/Movies`<br>`DELETE /api/Movies?id=1` |
| Categories | `GET /api/Categories`<br>`GET /api/Categories/GetCategory?id=1` | `POST` `PUT` `/api/Categories`<br>`DELETE /api/Categories?id=1` |
| Tags | `GET /api/Tags`<br>`GET /api/Tags/GetTag?id=1` | `POST` `PUT` `/api/Tags`<br>`DELETE /api/Tags?id=1` |
| Casts | `GET /api/Casts`<br>`GET /api/Casts/GetCastById?id=1` | `POST` `PUT` `/api/Casts`<br>`DELETE /api/Casts?id=1` |
| Reviews | `GET /api/Reviews`<br>`GET /api/Reviews/GetReview?id=1`<br>`GET /api/Reviews/GetReviewsByMovie?movieId=1` | `POST` `PUT` `/api/Reviews`<br>`DELETE /api/Reviews?id=1` |

Ready-to-run sample requests are in [`MovieApi.WebApi.http`](Presentation/MovieApi.WebApi/MovieApi.WebApi.http).

## Getting started

### Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server LocalDB, or any SQL Server instance

### Run the project

```bash
git clone https://github.com/ygmraslan/MovieApi.git
cd MovieApi
dotnet run --project Presentation/MovieApi.WebApi --launch-profile http
```

On first start in Development, the API creates the database and adds fictional sample content. Once it is running, open `http://localhost:5057/swagger` on your own machine.

### Use a different SQL Server

Keep your connection string out of the repository with user secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your connection string>" --project Presentation/MovieApi.WebApi
```

## Limitations

The API has no authentication, so it is meant for learning and local use.

## Acknowledgements

The project started from the [ASP.NET Core 9.0 Onion Architecture, CQRS & MediatR](https://www.youtube.com/playlist?list=PLKnjBHu2xXNMeZpkBN-fwJO2F7WfEuyfS) video series. Reviews, movie relations, search, validation and error handling were added on top of it.
