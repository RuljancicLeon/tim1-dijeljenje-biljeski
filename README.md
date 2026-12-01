# Dijeljenje bilješki

Mali web-prototip za projekt tima 1.

## Pokretanje

Pokrenite statički poslužitelj iz glavne mape projekta:

    python -m http.server 8000

Zatim u pregledniku otvorite http://localhost:8000. Poslužitelj držite pokrenutim dok koristite aplikaciju; za gašenje pritisnite Ctrl+C u terminalu. Nisu potrebne dodatne biblioteke ni Docker.

## Funkcionalnosti u Sprintu 1

- Izrada i pregled studentskog profila.
- Stvaranje predmeta i pregled popisa predmeta.
- Stvaranje predavanja uz povezivanje s odabranim predmetom.
- Pregled predavanja pripadajućih odabranom predmetu.

Navigacija u zaglavlju povezuje stranice Profil, Predmeti i Predavanja.

## Pohrana podataka

Profil, predmeti i predavanja spremaju se u localStorage preglednika. Podaci ostaju dostupni u istom pregledniku, na istom uređaju i na istoj adresi aplikacije. Ne sinkroniziraju se između računala i nisu zamjena za poslužiteljsku bazu podataka ili prijavu korisnika.
