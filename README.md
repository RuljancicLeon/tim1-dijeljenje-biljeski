# Dijeljenje bilješki

Mali web-prototip za projekt tima 1. Sprint 3 dodaje ASP.NET Core API za studentski profil; predmeti i predavanja zasad ostaju u `localStorage` preglednika.

## Pokretanje cijele aplikacije

Uz Docker Desktop pokrenite iz glavne mape projekta:

    docker compose up --build

Otvorite http://localhost:8080. Za drugi port postavite `APP_PORT` prije pokretanja. Zaustavite aplikaciju s Ctrl+C i po želji uklonite kontejnere naredbom `docker compose down`. SQLite baza ostaje u Docker volumenu `notes-data`.

Nginx poslužuje sučelje i prosljeđuje `/api` zahtjeve ASP.NET Core backendu. OpenAPI specifikacija dostupna je na `/openapi/v1.json`, a provjera rada API-ja na `/health`.

## Backend za profil

Projekt API-ja nalazi se u `backend/Notes.Api`. Dostupni su `GET /api/profile` i `PUT /api/profile`. Ako profil još ne postoji, GET vraća 404; PUT ga stvara ili ažurira. Detalji implementacije i primijenjeni obrasci opisani su u [backend/README.md](backend/README.md).

Profil se sprema u SQLite bazu na poslužitelju. Predmeti i predavanja se u ovom Sprintu i dalje spremaju lokalno u pregledniku.

## Backend za predmete

Isti API nudi `GET /api/courses`, `GET /api/courses/{id}`, `POST /api/courses` i `GET /api/courses/search?query=...&by=name|code`. Predmeti se spremaju u istu SQLite bazu. Stranica Predmeti u sučelju zasad i dalje koristi `localStorage`. Detalji i primijenjeni obrasci opisani su u [backend/COURSES-LARISA.md](backend/COURSES-LARISA.md).

## Backend za predavanja i bilješke

API nudi `GET` i `POST /api/courses/{courseId}/lectures` za pregled i stvaranje predavanja predmeta, `GET /api/lectures/{id}` te `GET` i `POST /api/lectures/{lectureId}/notes` za pregled i učitavanje bilješki predavanja. Podaci se spremaju u istu SQLite bazu. Stranica Predavanja zasad i dalje koristi `localStorage`. Detalji i primijenjeni obrasci (Factory Method, Facade, Observer) opisani su u [backend/LECTURES-LEON.md](backend/LECTURES-LEON.md).

Ako Docker volumen `notes-data` postoji iz ranije verzije, nove tablice se neće stvoriti; tada jednom pokrenite `docker compose down -v` (briše i spremljene podatke).

## Testovi backenda

Uz instaliran .NET 10 SDK pokrenite iz glavne mape projekta:

    dotnet test backend/Notes.Api.Tests
