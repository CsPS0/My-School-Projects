# Borvidek

DESKTOP feladat, 2026. 11.30. – 12.06.

Feladatleírás és források: `Borvidek feladat.pdf`, `borvidek.csv`

## Indítás

Megoldás: `solticsongor-Borvidek/solticsongor-Borvidek.slnx`

| Projekt | Típus |
|---|---|
| `API` | REST API (controller), http://localhost:5198 |
| `Console` | konzol |
| `GUI` | WPF (grafikus) |
| `BorvidekLib` | osztálykönyvtár |

```powershell
dotnet run --project "solticsongor-Borvidek/API/API.csproj" --launch-profile http
dotnet run --project "solticsongor-Borvidek/Console/Console.csproj"
dotnet run --project "solticsongor-Borvidek/GUI/GUI.csproj"
```

Az API-t indítsd el először (külön terminálban), a konzol és a grafikus alkalmazás azt hívja.
