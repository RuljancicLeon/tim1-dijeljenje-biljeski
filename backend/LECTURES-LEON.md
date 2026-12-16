# Backend predavanja i bilješki — Leon (KAN-56)

API za predavanja i bilješke dodan je u postojeći ASP.NET Core projekt `backend/Notes.Api` i koristi istu SQLite bazu kao profil i predmeti. Kod je u mapi `backend/Notes.Api/Lectures`.

## Krajnje točke

| Metoda i putanja | Opis | Odgovori |
|---|---|---|
| `GET /api/courses/{courseId}/lectures` | predavanja predmeta, redom stvaranja | 200, 404 ako predmet ne postoji |
| `POST /api/courses/{courseId}/lectures` | stvara predavanje iz `{ "name": "..." }` | 201 s `Location` zaglavljem, 400, 404 |
| `GET /api/lectures/{id}` | jedno predavanje | 200, 404 |
| `GET /api/lectures/{lectureId}/notes` | bilješke predavanja, redom učitavanja | 200, 404 ako predavanje ne postoji |
| `POST /api/lectures/{lectureId}/notes` | učitava bilješku iz `{ "title": "...", "content": "..." }` | 201, 400, 404 |

Provjera unosa: naziv predavanja je obavezan i ima najviše 120 znakova. Naslov i sadržaj bilješke su obavezni; naslov ima najviše 120, a sadržaj najviše 20 000 znakova. Ako predmet ili predavanje iz putanje ne postoji, vraća se 404 prije provjere unosa. Greške se vraćaju kao `{ "message": "..." }`, isto kao kod profila i predmeta.

Primjer odgovora za bilješku:

    { "id": 1, "lectureId": 2, "title": "Bilješke s prvog sata", "content": "...", "uploadedAt": "2026-12-16T09:30:00+00:00" }

## Obrasci dizajna

1. **Creational — Factory Method:** `LectureNoteFactory` (LectureNoteFactory.cs) definira metodu `Create`, a `TextLectureNoteFactory` stvara bilješku: povezuje je s predavanjem, čisti naslov od razmaka i postavlja vrijeme učitavanja preko `TimeProvider`. Facade ovisi samo o apstraktnoj tvornici, a testovi vrijeme mogu zamijeniti fiksnim.
2. **Structural — Facade:** `LectureFacade` (LectureFacade.cs) daje kontroleru pet operacija: `GetLecturesForCourseAsync`, `CreateLectureAsync`, `GetLectureAsync`, `GetNotesAsync` i `UploadNoteAsync`. Iza njih provjerava postoji li predmet ili predavanje, provjerava unos, koristi tvornicu, sprema preko repozitorija i objavljuje događaj. `LectureController` ne zna za te dijelove.
3. **Behavioral — Observer:** nakon spremanja bilješke Facade objavi `NoteUploadedEvent` preko `NoteUploadedPublisher` (NoteUploadedObservers.cs), koji ga proslijedi svim registriranim `INoteUploadedObserver` promatračima. Zasad postoji jedan, `LoggingNoteUploadedObserver`, koji zapiše obavijest „Učitana je bilješka 5 na predavanje 3.” Novi promatrač dodaje se novom klasom i jednom registracijom u `LectureServiceCollectionExtensions`, bez izmjene Facadea. Ako promatrač baci grešku, ona se zapiše kao upozorenje, a ostali promatrači i odgovor korisniku nisu pogođeni jer je bilješka tada već spremljena.

U jednoj rečenici: kontroler preda zahtjev Facadeu, Facade bilješku stvori preko Factoryja, spremi je i objavi događaj promatračima.

## Napomene

- Zajednički `NotesDbContext` nije mijenjan: `LectureConfiguration` i `LectureNoteConfiguration` pronalaze se automatski. U `Program.cs` dodan je samo poziv `AddLecturesAndNotes()`.
- Predavanje je povezano s predmetom stranim ključem na tablicu `Courses`, a bilješka s predavanjem; Facade postojanje provjerava i sam kako bi vratio 404 s porukom.
- Facade za provjeru predmeta koristi postojeći `ICourseRepository` iz modula predmeta, bez izmjena u tom modulu.
- Bilješka je tekstualna (naslov i sadržaj u JSON-u); učitavanje datoteka nije dio KAN-56.
- Baza se stvara s `EnsureCreated`. Ako Docker volumen `notes-data` već postoji iz ranije verzije, tablice `Lectures` i `LectureNotes` neće se dodati; tada jednom pokreni `docker compose down -v` (briše i postojeće podatke).
- Sučelje stranice Predavanja i dalje koristi `localStorage`; povezivanje sučelja s ovim API-jem nije dio KAN-56.

## Testovi

    dotnet test backend/Notes.Api.Tests

`LecturesApiTests` pokreću API preko `WebApplicationFactory` sa zasebnom privremenom SQLite bazom za svaki test, uz fiksno vrijeme i dodatnog promatrača koji bilježi objavljene događaje. `LecturePatternTests` provjeravaju tvornicu, objavu događaja i promatrača za logiranje.
