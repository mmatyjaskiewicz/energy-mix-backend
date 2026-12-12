# Energy Mix - backend

[Live application](https://energy-mix-frontend-hn7h.onrender.com) | [Frontend repository](https://github.com/mmatyjaskiewicz/energy-mix-frontend)

The backend for Energy Mix provides UK electricity generation forecasts, calculates clean charging windows, and manages user accounts and charger reservations.

## Tech stack

- C# and .NET 8 with ASP.NET Core Web API
- Domain, Application, Infrastructure, and WebApi projects
- Entity Framework Core and PostgreSQL
- JWT in an HttpOnly cookie and BCrypt password hashing
- FluentValidation, global error handling, and rate limiting
- xUnit and Moq
- Docker Compose

## Features

- UK Carbon Intensity API integration
- Clean energy percentages and recommended charging windows
- User registration, login, logout, and session restoration
- Public catalog of seven sample chargers in the United Kingdom
- Create, list, and cancel a user's own reservations
- Input, reservation conflict, and past-time validation
- Consistent error responses and request rate limiting

## Run the full application locally

You need Docker Desktop or Docker Engine with Docker Compose v2, and access to the public frontend repository.

```powershell
git clone https://github.com/mmatyjaskiewicz/energy-mix-backend.git
cd energy-mix-backend
Copy-Item .env.example .env
docker compose up --build
```

Compose starts PostgreSQL, the API, and the frontend fetched from the frontend repository's `development` branch. The first startup may take a few minutes while dependencies and images are downloaded and built.

By default, Compose starts the API with `ASPNETCORE_ENVIRONMENT=Development`. In this environment, the API applies database migrations and seeds sample data.

- Frontend: [http://localhost:4200](http://localhost:4200)
- API: [http://localhost:8080](http://localhost:8080)
- PostgreSQL from the host: `localhost:5433`

The local seeder adds seven chargers and a demo account: username `User`, password `password`. These credentials are for local development only.

To stop the application, press `Ctrl+C`, then run:

```powershell
docker compose down
```

The local `.env` file configures the database and API. Starting values are provided in `.env.example`; change them before starting Compose if needed. Do not use the sample JWT key or database password outside local development.

## Run only the backend

You need the .NET 8 SDK and a local PostgreSQL instance. Set `ConnectionStrings__DefaultConnection` and the other required values in your environment or a local `.env` file, then run:

```powershell
dotnet run --project WebApi
```

Run the unit tests from the repository root with:

```powershell
dotnet test
```

## API endpoints

- `GET /api/carbonintensity/energy-mix` - energy mix forecast
- `POST /api/carbonintensity/charging-window` - best window for the requested charging duration
- `GET /api/chargers` - public charger catalog
- `POST /api/auth/register` and `POST /api/auth/login` - registration and login
- `GET /api/auth/me` and `POST /api/auth/logout` - user session
- `GET /api/reservations`, `POST /api/reservations`, and `DELETE /api/reservations/{id}` - reservations for the signed-in user

## Contributing

See [`AGENTS.md`](AGENTS.md) for this repository's branch and merge rules.
