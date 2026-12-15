# Backend predmeta — Larisa (KAN-55)

API za predmete dodan je u postojeći ASP.NET Core projekt `backend/Notes.Api` i koristi istu SQLite bazu kao profil. Kod je u mapi `backend/Notes.Api/Courses`.

## Krajnje točke

| Metoda i putanja | Opis | Odgovori |
|---|---|---|
| `GET /api/courses` | popis svih predmeta, poredan po nazivu | 200 |
| `GET /api/courses/{id}` | jedan predmet | 200, 404 ako ne postoji |
| `POST /api/courses` | stvara predmet iz `{ "name": "...", "code": "..." }` | 201 s `Location` zaglavljem, 400 za neispravan unos |
| `GET /api/courses/search?query=...&by=name\|code` | pretraživanje po nazivu (zadano) ili oznaci | 200, 400 bez pojma ili za nepoznat `by` |

Provjera unosa: naziv i oznaka su obavezni, naziv ima najviše 120, a oznaka najviše 20 znakova. Pojam za pretraživanje je obavezan. Greške se vraćaju kao `{ "message": "..." }`, isto kao kod profila.

## Obrasci dizajna

1. **Creational — Factory Method:** `CourseFactory` (CourseFactory.cs) definira metodu `Create`, a `StandardCourseFactory` stvara predmet: uklanja razmake iz naziva i oznaku sprema velikim slovima. Pravila stvaranja su na jednom mjestu; `Id` dodjeljuje baza.
2. **Structural — Facade:** `CourseFacade` (CourseFacade.cs) daje kontroleru četiri operacije: `GetAllAsync`, `GetByIdAsync`, `CreateAsync` i `SearchAsync`. Iza njih povezuje validator, tvornicu, spremište i strategije pretraživanja, pa `CourseController` ne zna za te dijelove.
3. **Behavioral — Strategy:** `ICourseSearchStrategy` (CourseSearchStrategies.cs) ima dvije implementacije. `NameCourseSearchStrategy` traži dio naziva, a `CodeCourseSearchStrategy` početak oznake; obje ne razlikuju velika i mala slova. Facade bira strategiju prema parametru `by`. Novi način pretraživanja dodaje se novom klasom i jednom registracijom u `CourseServiceCollectionExtensions`.

U jednoj rečenici: kontroler preda zahtjev Facadeu, Facade kod stvaranja koristi Factory, a kod pretraživanja odabere Strategy.

## Napomene

- Zajednički `NotesDbContext` nije mijenjan: `CourseConfiguration` pronalazi se automatski preko `ApplyConfigurationsFromAssembly`. U `Program.cs` dodan je samo poziv `AddCourses()`.
- Baza se stvara s `EnsureCreated`, kao i za profil. Ako Docker volumen `notes-data` već postoji iz ranije verzije bez predmeta, tablica `Courses` neće se dodati; tada jednom pokreni `docker compose down -v` (briše i spremljeni profil).
- Sučelje stranice Predmeti i dalje koristi `localStorage`; povezivanje sučelja s ovim API-jem nije dio KAN-55.
- Pretraživanje filtrira predmete u memoriji kako bi usporedba bez obzira na velika i mala slova radila i za hrvatska slova (SQLite `LIKE` to radi samo za ASCII). Za mali broj predmeta u prototipu to je dovoljno.

## Testovi

    dotnet test backend/Notes.Api.Tests

Testovi pokreću API preko `WebApplicationFactory` sa zasebnom privremenom SQLite bazom za svaki test.
