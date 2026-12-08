# Allatkertek

DESKTOP feladat, 2026. 12.07. – 12.13.

Feladatleírás és források: `Allatkertek_RestApi.pdf`, `allatkertek.csv`

## Indítás

Megoldás: `solticsongor-Allatkertek/solticsongor-Allatkertek.slnx`

| Projekt | Típus |
|---|---|
| `API` | REST API (controller), http://localhost:5197 |
| `Console` | konzol |
| `GUI` | WPF (grafikus) |
| `AllatkertLib` | osztálykönyvtár |

```powershell
dotnet run --project "solticsongor-Allatkertek/API/API.csproj" --launch-profile http
dotnet run --project "solticsongor-Allatkertek/Console/Console.csproj"
dotnet run --project "solticsongor-Allatkertek/GUI/GUI.csproj"
```

Az API-t indítsd el először (külön terminálban), a konzol és a grafikus alkalmazás azt hívja.
