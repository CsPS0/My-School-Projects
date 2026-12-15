# Mit generál a Visual Studio, és mit írok én?

## Ezeket a Visual Studio csinálja (nem gépelem)

| Mi | Hogyan |
|---|---|
| Solution, Api, Lib, Konzol, Gui projektek | New Project sablonok |
| `Program.cs` alapja (AddControllers, Build, MapControllers, Run) | Web API sablon |
| `launchSettings.json` a porttal | Web API sablon |
| Controller váza (Get/Post/Put/Delete, `[Route]`, `[ApiController]`) | Controllers > Add > Controller > „API Controller with read/write actions” |
| Üres osztály és interfész fájlok | Add > Class / Interface |
| `MainWindow.xaml` és `.xaml.cs` | WPF sablon |
| Eseménykezelő metódusok (`Felvitel_Click`, `Kat_Valtozott`) | XAML-ben `Click="` után „New Event Handler”, majd F12 |
| `using` sorok | `Ctrl+.` a piros szón |
| Projekthivatkozások, Swashbuckle és JwtBearer csomag | jobb klikk > Add Project Reference / Manage NuGet Packages |
| CSV „Copy if newer” | Properties ablak |
| `{ get; set; }` tulajdonság, konstruktor | `prop` + Tab + Tab, `ctor` + Tab + Tab |

## Ezeket én írom meg

- **Api `Program.cs`:** a négy Swagger-sor és az `AddSingleton`, ha kell, a JWT sorok. A WeatherForecast fájlokat törlöm.
- **Lib:** a `Termek` record tulajdonságai és a `Beolvas`, az interfész metódusfejlécei, és a teljes `RestApiHandler` (jegyzet 5. pont).
- **Api:** a `TermekStore` (Dictionary, CSV beolvasás, `AddNew` ellenőrzéssel). A controllerben a generált metódusok törzsét és visszatérési típusát átírom.
- **Konzol:** a `Program.cs` (try-catch, `GetById`, LINQ kiírások a feladat sorszámával).
- **WPF:** a XAML elemek (Label, TextBox, ComboBox `{Binding}`-gal, Button), a `MainWindowViewModel` osztály, a `DataContext = vm;` sor, és a kattintás-metódusok törzse (ellenőrzés, majd `AddNew`).

## Sorrend a dolgozaton

1. Api, Swagger működik, felírom a portot.
2. Lib: record és interfész.
3. Store és controller, kipróbálom Swaggerben.
4. `RestApiHandler` a Libben.
5. Konzol.
6. WPF.
7. Ha marad időm: extra ellenőrzések.

Amit a feladatlap nem kér (PUT/DELETE, JWT, extra ellenőrzés), azt kihagyom.
