# Felhasználói Útmutató

## A Játék Célja
Gondoskodj a választott karakteredről, tartsd magasan az értékeit, keress pénzt mini-játékokkal, és próbálj meg minél tovább túlélni!

## Kezelőszervek
- **Karakterválasztás:** A főképernyőn választhatsz Csongor és Dávid közül.
- **Etetés (Feed):** Növeli a jóllakottságot (Hunger bar).
- **Játék (Play):** Növeli a boldogságot (Happiness bar).
- **Itatás (Drink):** Növeli a szomjúság-jelzőt (Thirst bar).
- **Gyógyszer (Medicine 1/2/3):** Beteg karakternek 1, 2 vagy 3 tablettát adhatsz. Csak a helyes adag gyógyít, a rossz adag megöli a karaktert.
- **Shop (Bolt):** Ruhák vásárlása Csongor számára.
- **Games (Játékok):** Mini-játékok indítása.
- **Settings:** Ablakmódok és felbontás állítása.

## Állapotjelzők
- **Hunger (Éhség):** Ha eléri a 0-t, a karakter élete fog csökkenni.
- **Happiness (Boldogság):** Játékkal tartható szinten.
- **Thirst (Szomjúság):** Folyamatosan csökken. Ha eléri a 0-t, a karakter élete fog csökkenni (az éhségtől függetlenül).
- **Health (Egészség):** Az éhség vagy a szomjúság elhanyagolása esetén csökken. Ha 0, a karakter elpusztul.
- **Sickness (Betegség):** Véletlenszerű esemény. Ilyenkor az értékek kétszer gyorsabban csökkennek.

## Gyógyszer adagolása
Betegség esetén az állapotsor kiírja a betegség súlyosságát:

| Súlyosság | Helyes adag |
|---|---|
| mild (enyhe) | 1 tabletta |
| serious (komoly) | 2 tabletta |
| severe (súlyos) | 3 tabletta |

- Helyes adag: a karakter meggyógyul és +30 életet kap.
- Túl kevés vagy túl sok tabletta: a karakter elpusztul.
- Egészséges karakternek adott gyógyszer nem csinál semmit.

## Bolt & Öltöztetés (Csak Csongornak)
A Boltban (Shop) különböző kiegészítőket vásárolhatsz:
- **Kalapok, Pólók, Nadrágok:** Válaszd ki a kívánt terméket, és kattints a **Buy** gombra.
- **Eladás:** Ha nincs szükséged egy ruhára, a vételár feléért eladhatod (**Sell**).
- **Öltöztetés:** A vásárolt ruhákat a nyilak segítségével cserélheted a karaktereden.

## Mini-játékok (Pénzszerzés)
- **Snake (Kígyó):** Gyűjts almákat, hogy növeld a hosszad és a pontszámod. Minden alma pénzt (Money) ér!
- **TicTacToe (Amőba):** Játssz a gép ellen. Győzelem esetén jutalmat kapsz.

## Dicsőséglista (Scoreboard)
A főmenüben elérhető Scoreboard mutatja a legjobb eredményeket:
- Név, túlélési idő és gyűjtött érmék alapján rangsorolva.
- **Died with Pride:** Ha a karaktered 5 percig életben marad, megkapja ezt a különleges minősítést.

## Mentés & Betöltés
- A játék automatikusan mentésre kerül a kisállat neve alapján (`Név.json`).
- Indításkor a **Load Game** menüpontban választhatsz a korábbi mentéseid közül.

## Tippek
- Figyelj a karakter arckifejezésére! Ha éhes, szomorú vagy beteg, a kép megváltozik.
- Betegség esetén olvasd el a súlyosságot, mielőtt gyógyszert adsz!
- Ne feledkezz meg az itatásról: a szomjúság gyorsabban fogy, mint gondolnád.
- A háttérben futás: Az 'X' gombbal tálcára csukható a játék. Teljes kilépés: **Main Menu -> Exit**.
