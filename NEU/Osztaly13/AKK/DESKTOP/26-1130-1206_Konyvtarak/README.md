# Konyvtarak

DESKTOP feladat, 2026. 11.30. – 12.06.

Feladatleírás és források: `Konyvtarak dolgozat.pdf`, `konyvtarak.csv`

## Indítás

Megoldás: `solticsongor-Konyvtarak/solticsongor-Konyvtarak.slnx`

| Projekt | Típus |
|---|---|
| `API` | REST API (controller), http://localhost:5199 |
| `Console` | konzol |
| `GUI` | WPF (grafikus) |
| `KonyvtarLib` | osztálykönyvtár |

```powershell
dotnet run --project "solticsongor-Konyvtarak/API/API.csproj" --launch-profile http
dotnet run --project "solticsongor-Konyvtarak/Console/Console.csproj"
dotnet run --project "solticsongor-Konyvtarak/GUI/GUI.csproj"
```

Az API-t indítsd el először (külön terminálban), a konzol és a grafikus alkalmazás azt hívja.
