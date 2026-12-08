# JarmuOsztaly

TESTING feladat, 2026. 12.07. – 12.13.

Feladatleírás: `feladat.txt`, a tesztelt oldal: `fooldal.html`, `jarmu.js`, `style.css`

## Indítás

Megoldás: `solticsongor-JarmuOsztaly/solticsongor-JarmuOsztaly.slnx`

| Projekt | Típus |
|---|---|
| `Test` | Selenium teszt (NUnit) |

```powershell
dotnet test "solticsongor-JarmuOsztaly/solticsongor-JarmuOsztaly.slnx"
```

A tesztek látható Brave ablakban futnak. Brave nélkül minden teszt hibával bukik. A ChromeDriver 158-as verziójú, ezért 158-as Brave kell hozzá (`C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe`).

Az oldal másolata a `Test/oldal` mappában van, így a megoldás magában is futtatható.

## Az oldal hibái

A tesztek az oldal jelenlegi működését ellenőrzik, ezért ezek a hibák is a várt eredmények közé kerültek:

- `Kamion_RakomanyFelirata`: a rakománynál „Jelenlegi sebesség: 3 tonna” áll.
- `Kamion_Lerakodas_KerdesSzovege`: lerakodáskor a kérdés „felrakodni” szót használ.
- `Motor_TobbSebessegValtozas_UzemanyagCsokken`: az üzemanyag szint negatív lesz (-16%).
