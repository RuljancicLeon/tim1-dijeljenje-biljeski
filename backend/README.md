# Backend profila — Niko

Backend je mali ASP.NET Core Web API s SQLite bazom. API trenutačno obrađuje samo studentski profil.

## Pokretanje i pregled

Iz glavne mape pokreni `docker compose up --build`, zatim otvori `http://localhost:8080`. Sučelje poziva API preko iste adrese, a OpenAPI opis dostupan je na `http://localhost:8080/openapi/v1.json`.

- `GET /api/profile` vraća spremljeni profil ili status 404 ako profil još nije izrađen.
- `PUT /api/profile` izrađuje profil ako ne postoji ili sprema izmjene postojećeg profila.
- `GET /health` vraća jednostavan status rada API-ja.

SQLite datoteka nalazi se u Docker volumenu `notes-data`, pa se podaci zadržavaju nakon ponovnog pokretanja kontejnera.

## Obrasci dizajna

1. **Creational — Factory Method:** `ProfileFactory` definira način izrade profila, a `StudentProfileFactory` stvara profil s početnim ID-em i očišćenim vrijednostima. To drži pravila stvaranja na jednom mjestu.
2. **Structural — Facade:** `ProfileFacade` daje kontroleru jednostavne operacije `GetAsync` i `SaveAsync`. Iza njih provjerava unos, čita spremište i odabire način spremanja.
3. **Behavioral — Strategy:** `CreateProfileSaveStrategy` i `UpdateProfileSaveStrategy` odvojeno spremaju novi i postojeći profil. Facade bira strategiju prema tome postoji li profil.

U jednoj rečenici: kontroler preda zahtjev Facadeu, Facade odabere strategiju, a Factory stvara profil samo u slučaju prvog spremanja.
