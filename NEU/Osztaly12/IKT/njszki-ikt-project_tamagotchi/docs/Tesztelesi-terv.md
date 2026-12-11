# Tesztelési terv

## Cél
Annak ellenőrzése, hogy a kisállat játékszabályai (`tamagotchiLib`) a feladatleírás szerint működnek: az állapotok változása, az akciók hatása, a betegség és a gyógyszeradagolás, valamint a mentés és betöltés.

## Hatókör
- **Tesztelt:** a `tamagotchiLib` osztálykönyvtár (`Pet`, `CsongorPet`, `DavidPet`, `PetSaveData`, `PetSaveManager`).
- **Nem automatizált:** az Avalonia felület (gombok, képek, mini-játékok). Ezeket kézzel ellenőrizzük a játék futtatásával.

## Eszközök és környezet
- MSTest (`tamagotchiLib.Tests` projekt)
- Futtatás: `dotnet test tamagotchiLib.Tests/tamagotchiLib.Tests.csproj` a `Tamagotchi-NonchalanTeam` mappából

## Tesztesetek

| # | Terület | Mit ellenőrzünk | Elvárt eredmény |
|---|---|---|---|
| 1 | Kezdőállapot | Új kisállat értékei | Éhség, szomjúság, boldogság, egészség 100, kor 0, él |
| 2 | Etetés | `Feed()` | Az éhség-érték nő, legfeljebb 100 |
| 3 | Itatás | `Drink()` | A szomjúság-érték 25-tel nő, legfeljebb 100 |
| 4 | Idő múlása | `UpdateState()` | Éhség, szomjúság és boldogság csökken |
| 5 | Betegség | Beteg kisállat | Az értékek kétszer gyorsabban csökkennek |
| 6 | Éhezés | Éhség 0 | Az egészség tikkenként 5-tel csökken, végül meghal |
| 7 | Szomjazás | Szomjúság 0, etetés mellett | Az egészség csökken, végül meghal |
| 8 | Gondozás | Rendszeres etetés és itatás | A kisállat életben marad, egészsége 100 |
| 9 | Betegség súlyossága | `IsSick = true` | Súlyosság 1 és 3 között; egészségesnél 0 |
| 10 | Helyes adag | `GiveMedicine(súlyosság)` | Meggyógyul, +30 egészség |
| 11 | Túladagolás | Több tabletta a súlyosságnál | Meghal, `Overdose` eredmény |
| 12 | Aluladagolás | Kevesebb tabletta | Meghal, `Underdose` eredmény |
| 13 | Gyógyszer egészségesnek | `GiveMedicine` beteg nélkül | Nincs hatás, `NotSick` |
| 14 | Halott kisállat | Akciók halál után | Etetés, itatás, gyógyszer nem változtat semmit |
| 15 | Életkor | 60 tikk = 1 év | A kor nő; fiatal "Play", felnőtt "Party" akció |
| 16 | 5 perces limit | 5 perc eltelt | Meghal "Died with Pride" jelzéssel |
| 17 | Véletlen betegség | Dávid sok tikken át | Egyszer megbetegszik; Csongor véletlenül nem |
| 18 | Mentés | `SavePet` | JSON fájl készül, benne az éhség és a szomjúság |
| 19 | Betöltés | `LoadPet`, `ToPet` | Minden érték (szomjúság, súlyosság is) visszaáll |
| 20 | Régi mentés | Szomjúság nélküli JSON | A kisállat 100-as szomjúsággal töltődik be |
| 21 | Offline idő | `ApplyTimeElapsed` | Az eltelt idő csökkenti az értékeket, 0-nál sebez |
| 22 | Hibás mentés/betöltés | Üres útvonal, null kisállat, hiányzó vagy sérült fájl | Kivételt dob, nem omlik össze csendben |

## Kézi ellenőrzés (felület)
1. Új játék indítása, karakter választása, név megadása.
2. A Thirst sáv csökken; a DRINK gomb növeli.
3. Betegségnél az állapotsor kiírja a súlyosságot (mild/serious/severe).
4. Helyes tablettaszám: a kisállat meggyógyul. Rossz: a kisállat meghal, és a kép "meghalt"-ra vált.

## Elfogadási feltétel
Minden automatikus teszt sikeres, és a kézi lépések az elvárt eredményt adják.
