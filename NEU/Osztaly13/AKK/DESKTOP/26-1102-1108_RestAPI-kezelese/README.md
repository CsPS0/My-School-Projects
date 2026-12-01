# RestAPI kezelese

DESKTOP feladat, 2026. 11.02. – 11.08.

Feladatleírás és források: `feladat.txt`

## Indítás

Megoldás: `solticsongor-RestAPI-kezeles/solticsongor-RestAPI-kezeles.sln`

| Projekt | Típus |
|---|---|
| `GUI` | WPF (grafikus) |
| `GUI-Library` | osztálykönyvtár |
| `Console` | konzolos alkalmazás |
| `ConsoleLib` | osztálykönyvtár a konzolhoz (REST API kliens) |

```powershell
dotnet run --project "solticsongor-RestAPI-kezeles/GUI/GUI.csproj"
```

Konzolos változat:

```sh
dotnet run --project "solticsongor-RestAPI-kezeles/Console"
```

## Konzolos változat használata

API: `https://www.dnd5eapi.co/api/2014/monsters`

1. Kiírja a szörnyek számát (egyszerű érték).
2. Kilistázza az első 40 szörnyet (összetett adatsorozat).
3. `Monster's ID:` kérdésre egy szörny **index**ét kell megadni a listából, pl. `aboleth`, `imp`, `bandit-captain`, `adult-black-dragon` (összetett adat).

- Szóköz helyett kötőjel kell (`bandit-captain`, nem `Bandit Captain`).
- Csak szörnyek működnek; varázslat (pl. `acid-arrow`) vagy ismeretlen azonosító esetén újra kérdez.
- Üres sor: kilépés.
