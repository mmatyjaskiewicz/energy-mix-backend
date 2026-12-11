# Energy Mix — backend

Backend aplikacji Energy Mix udostępnia prognozy brytyjskiego miksu energetycznego, oblicza czyste okna ładowania i obsługuje konta użytkowników oraz rezerwacje ładowarek.

> **Wdrożona aplikacja:** [Otwórz Energy Mix](https://energy-mix-frontend-hn7h.onrender.com)

## Stack technologiczny

- C# i .NET 8 z ASP.NET Core Web API
- Domain, Application, Infrastructure i WebApi
- Entity Framework Core i PostgreSQL
- JWT w ciasteczku HttpOnly oraz BCrypt
- FluentValidation, globalna obsługa błędów i rate limiting
- xUnit i Moq
- Docker Compose

## Funkcjonalności

- Pobieranie prognozy miksu energetycznego z UK Carbon Intensity API
- Obliczanie udziału czystej energii i rekomendowanego okna ładowania
- Rejestracja, logowanie, wylogowanie i odtwarzanie sesji użytkownika
- Publiczna lista siedmiu przykładowych ładowarek w Wielkiej Brytanii
- Tworzenie, przeglądanie i anulowanie własnych rezerwacji
- Walidacja danych, konfliktów rezerwacji i terminów z przeszłości
- Ujednolicone odpowiedzi błędów oraz ograniczanie liczby żądań

## Uruchomienie całej aplikacji lokalnie

Wymagany jest Docker Desktop lub Docker Engine z Docker Compose v2 oraz dostęp do publicznego repozytorium frontendu.

```powershell
git clone https://github.com/mmatyjaskiewicz/energy-mix-backend.git
cd energy-mix-backend
Copy-Item .env.example .env
docker compose up --build
```

Compose uruchamia PostgreSQL, API oraz frontend pobrany z gałęzi `development` repozytorium frontendowego. Przy pierwszym starcie pobranie zależności i zbudowanie obrazów może zająć kilka minut. Migracje i przykładowe dane są przygotowywane przez API w środowisku `Development`.

- Frontend: [http://localhost:4200](http://localhost:4200)
- API: [http://localhost:8080](http://localhost:8080)
- PostgreSQL z hosta: `localhost:5433`

Lokalny seeder tworzy siedem ładowarek i konto demonstracyjne: użytkownik `User`, hasło `password`. Są to dane wyłącznie do lokalnego developmentu.

Aby zakończyć działanie, użyj `Ctrl+C`, a następnie:

```powershell
docker compose down
```

Plik `.env` jest używany lokalnie do konfiguracji bazy i API. Wartości startowe znajdują się w `.env.example`; można je zmienić przed uruchomieniem Compose. Nie należy używać przykładowego klucza JWT ani hasła do bazy poza lokalnym środowiskiem.

## Uruchomienie samego backendu

Wymagane są .NET 8 SDK oraz lokalny PostgreSQL. Ustaw `ConnectionStrings__DefaultConnection` i pozostałe wymagane wartości w środowisku albo w lokalnym pliku `.env`, a następnie uruchom:

```powershell
dotnet run --project WebApi
```

Testy jednostkowe można uruchomić z katalogu repozytorium:

```powershell
dotnet test
```

## Endpointy API

- `GET /api/carbonintensity/energy-mix` — prognoza miksu energetycznego
- `POST /api/carbonintensity/charging-window` — najlepsze okno dla zadanej długości ładowania
- `GET /api/chargers` — publiczna lista ładowarek
- `POST /api/auth/register` i `POST /api/auth/login` — rejestracja i logowanie
- `GET /api/auth/me` i `POST /api/auth/logout` — sesja użytkownika
- `GET /api/reservations`, `POST /api/reservations` i `DELETE /api/reservations/{id}` — rezerwacje zalogowanego użytkownika
