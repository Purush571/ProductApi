# ProductApi

ASP.NET Core Web API (.NET 10) with CRUD operations. Includes Swagger UI (Swashbuckle). The first run downloads the package from NuGet.

## Run

Install the .NET 10 SDK, then in this folder:

    dotnet run

Open http://localhost:5080/swagger to try each operation in the browser. You can also
send the requests in `ProductApi.http` from Visual Studio
(VS Code needs the REST Client extension).

## Endpoints

| Method | URL                | Action   |
|--------|--------------------|----------|
| GET    | /api/products      | List all |
| GET    | /api/products/{id} | Get one  |
| POST   | /api/products      | Create   |
| PUT    | /api/products/{id} | Update   |
| DELETE | /api/products/{id} | Delete   |

Data is held in memory, so it is cleared when the app stops.

## Unit tests

The tests are in `../ProductApi.Tests` (xUnit). From the folder that holds the solution file, run:

    dotnet test

The first run needs internet access to download the test packages.
