# Dijeljenje bilješki

Mali web-prototip za projekt tima 1.

## Sprint 1 — KAN-8

Studentski profil može se kreirati i pregledati. U ovom prototipu profil se sprema u `localStorage` preglednika, pa je dostupan samo u istom pregledniku i na istom uređaju.

## Pokretanje

Otvorite `index.html` u pregledniku. Nisu potrebne dodatne biblioteke ni instalacija.

## Opseg

Ova početna verzija pokriva samo priču KAN-8. Poslovna logika za predmete i predavanja dodaje se u zasebnim dijelovima projekta.

## Sprint 1 — KAN-12

Stranica `lectures.html` omogućuje stvaranje predavanja i povezivanje s postojećim predmetom. Predavanje se sprema u `localStorage` pod ključem `biljeske.lectures`, u obliku `{ id, name, courseId }`, gdje je `courseId` id predmeta iz ključa `biljeske.courses` (`{ id, name }`).

Ako u `biljeske.courses` još nema nijednog predmeta, obrazac se ne prikazuje i stranica javlja da najprije treba dodati predmet. Predmet se ne stvara automatski.
