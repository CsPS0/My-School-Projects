# Horgaszengedelyek

TESTING feladat, 2026. 11.30. – 12.06.

Feladatleírás: `horgaszengedelyek.pdf`, diagram: `erdplus.png` (kiinduló változat)

| Fájl | Tartalom |
|---|---|
| `database/tables.sql` | táblák és mintaadatok |
| `database/users.sql` | szerepkörök, jogok és felhasználók |
| `database/elbiralas.sql` | az elbírálás: `elfogadhato` függvény |
| `testing/docker.compose.test.yaml` | teszt adatbázis (MySQL) |
| `testing/tests.sql` | tesztek |

## Indítás

```bash
cd "NEU/Osztaly13/AKK/TESTING/26-1130-1206_Horgaszengedelyek/testing"
docker compose -f docker.compose.test.yaml up -d --wait
docker compose -f docker.compose.test.yaml exec mysql-test sh -c "mysql -t -utestuser -ptestpass horgaszat < /tests.sql"
```

Minden sor végén `OK` vagy `HIBA` látszik, az utolsó táblázat az összesítés. A tesztek újra futtathatók, a végén `ROLLBACK` van.

Ha egy SQL fájl változik, előbb a takarítás kell, utána újra az indítás.

Takarítás: `docker compose -f docker.compose.test.yaml down`

Felhasználók (a jelszó a név):

| Felhasználó | Szerepkör | Jogok |
|---|---|---|
| `alfred` | `admin` | adatok olvasása, felvétele, módosítása, törlése, elbírálás |
| `bence` | `horgasz` | területek olvasása, elbírálás |

## Értelmezések

Ahol a leírás nem egyértelmű:

- Az életkort az engedély kezdőnapján nézzük. A kísérő 18 éves kortól számít felnőttnek.
- Az éves engedély kiadásának éve a kezdőnap éve.
- Ha egy időszakos engedély két évet érint, mindkét évi tagsági díj kell.
- A havi 5 nap az összes kiemelten védett területre együtt érvényes, ugyanaz a nap csak egyszer számít.
- A kísérő engedélye több egymást követő engedélyből is állhat, ha minden napot lefed.
