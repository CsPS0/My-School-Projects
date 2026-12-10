# RestAPI auth

DESKTOP feladat, 2026. 11.09. – 11.15.

## Indítás

Megoldás: `solticsongor-Auth/solticsongor-Auth.slnx`

| Projekt | Típus |
|---|---|
| `solticsongor-Auth` | REST API, http://localhost:5222 |

```powershell
dotnet run --project "solticsongor-Auth/solticsongor-Auth/solticsongor-Auth.csproj"
```

## Kipróbálás

Demó felhasználó: `demo` / `demo123`. A `POST /api/Auth/login` JWT tokent ad, ezzel hívható a `GET /api/Test/protected`. A lépések a `solticsongor-Auth.http` fájlban vannak.
