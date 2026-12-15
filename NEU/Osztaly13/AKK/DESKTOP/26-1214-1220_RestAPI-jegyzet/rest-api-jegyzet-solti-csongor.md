# REST API jegyzet – asztali alkalmazások fejlesztése szft2

Solti Csongor Péter | .NET 10

## 1. Kezdés lépésről lépésre

1. **Api projekt:** ASP.NET Core Web API, a neve Api, a solution neve a feladat neve. .NET 10, Authentication: None, **Configure for HTTPS és Enable OpenAPI support: kikapcsolva, Use controllers: bekapcsolva**.
2. **Swashbuckle:** `Swashbuckle.AspNetCore` csomag az Api-ba.
3. **`Program.cs` takarítása:** beírom a négy Swagger-sort (3. pont), az `AddSingleton` még nem kell. A két WeatherForecast fájlt kitörlöm.
4. **Próbaindítás:** http profil, `http://localhost:PORT/swagger`. Felírom a portot.
5. **Többi projekt:** Lib (Class Library), Konzol, Gui (WPF). Az Api, a Konzol és a Gui is hivatkozik a Lib projektre.
6. **CSV:** az Api projektbe kerül, **Copy if newer** beállítással.
7. **API megírása:** adatosztály és interfész a Libbe, Store és controller az Api-ba, végül az `AddSingleton` sor a `Program.cs`-be. Kipróbálom Swaggerben.
8. **Kliensek:** előbb a `RestApiHandler` a Libbe, a felírt porttal, utána a Konzol, végül a Gui.
9. **Futtatás együtt:** először az Api-t indítom, és nyitva hagyom, utána jön a kliens.

## 2. Lib

A Libbe az kerül, amit több projekt is használ: az adatosztály, az `ITermekStore` interfész és a `RestApiHandler` (5. pont). A példákban termékek vannak, minden CSV-oszlopból egy tulajdonság lesz. Az adatosztály egy `public record Termek`, mert azt a `Console.WriteLine` magától kiírja az összes adatával együtt. A public azért kell, hogy a többi projekt is lássa. A szövegeknek üres alapértéket adok, különben figyelmeztet a fordító. Ha egy oszlop „nem minden esetben adott”, `int?` lesz a típusa. Ha egy oszlopban csak egész számok vannak, és számolnom kell vele, akkor is int lesz, ha a feladatlapon szöveg. A `{ get; set; }` a JSON miatt kell. Röviden ez kb. ugyanaz, mint az eddigi feladatokban, nem kéne nehézséget okoznia...

```csharp
public int Id { get; set; }
public string Nev { get; set; } = "";
public string Kategoria { get; set; } = "";
public int Ar { get; set; }
public int? AkciosAr { get; set; }
```

Ugyanebbe a recordba írok egy statikus metódust is, amely egy CSV-sorból objektumot készít: `public static Termek Beolvas(string sor)`. Az elválasztót a fájl első sorából nézem ki, a `d[0]`, `d[1]`… sorrendje ugyanaz, mint a fejlécé. A nem kötelező oszlopnál megnézem, hogy üres-e, mert arra az `int.Parse` kivételt dob. Tizedes számhoz `double.Parse` kell (magyar gépen vesszőt vár), időtartamhoz `TimeSpan.Parse`, dátumhoz `DateTime.Parse`.

```csharp
string[] d = sor.Split(';');
return new Termek
{
    Id = int.Parse(d[0]),
    Nev = d[1],
    Kategoria = d[2],
    Ar = int.Parse(d[3]),
    AkciosAr = d[4] == "" ? null : int.Parse(d[4])
};
```

## 3. API

### Store: beolvasás és tárolás

Az adatokat az Api projektben a `public class TermekStore : ITermekStore` osztály tárolja (a fájl elejére using Lib (nem pedig use 🫡) kell). A konstruktora olvassa be a CSV-t egy `Dictionary`-be, ahol a kulcs az ID, így egy ID csak egyszer szerepelhet. Szöveges azonosítónál (például cikkszám) `Dictionary<string, Termek>` kell. Fájlba nem írok vissza semmit. Ha hiányzik a CSV, az API attól még elindul, csak minden kérésre 500-at ad. Ilyenkor az 1. pont 6. lépését nézem meg először. Ha rosszak az ékezetek, újra elmentem a fájlt UTF-8-ként.

```csharp
Dictionary<int, Termek> _adat;

public TermekStore()
{
    string fajl = Path.Combine(AppContext.BaseDirectory, "termekek.csv");
    _adat = File.ReadLines(fajl).Skip(1)
        .Select(Termek.Beolvas).ToDictionary(x => x.Id);
}
```

Ugyanebbe az osztályba jönnek a metódusok, a Libben lévő `public interface ITermekStore`-ba pedig csak a fejlécük, pontosvesszővel. A `GetById` null értéket ad, ha nincs találat. Az `AddNew` hamisat ad, ha hiányzik egy kötelező mező, vagy már van ilyen ID (ezt a `TryAdd` nézi meg). Ha a JSON-ból kimarad egy szám, 0 lesz belőle, ezért azt is nézem, az ID-nál is. Ha **az ID-t automatikusan kell generálni**, az if-ből kihagyom az ID-t, a végén pedig `uj.Id = _adat.Keys.Max() + 1;` után `_adat[uj.Id] = uj;` és `return true;` kell. Szűrt listához `_adat.Values.Where(x => x.Ar == ar)` kell.

```csharp
public IEnumerable<Termek> GetAll() => _adat.Values;

public Termek? GetById(int id) => _adat.GetValueOrDefault(id);

public bool AddNew(Termek uj)
{
    if (uj.Id <= 0 || string.IsNullOrEmpty(uj.Nev) || uj.Ar <= 0) return false;
    return _adat.TryAdd(uj.Id, uj);
}
```

### Mi kerül a Program.cs-be

A sablonban már benne van az `AddControllers()`, a `Build()`, a `MapControllers()` és a végén az `app.Run()`, ezeket meghagyom. A `builder.Services` sorokat a `Build()` elé írom, a többit utána, de még **az `app.Run()` elé**, mert ami utána van, az már nem fut le. Az `AddSingleton` miatt kapja meg a controller a Store-t, és mivel abból csak egy van, a felvitt új elem a következő lekérdezésben is látszik. **A fájl elejére `using Api` és `using Lib` kell.** Ha benne maradt az `app.UseHttpsRedirection()` sor, kitörlöm.

```csharp
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ITermekStore, TermekStore>();
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
```

### Controller

A feladat szerint osztályt kell készíteni a végpontoknak, ez lesz a controller: Controllers mappa > jobb klikk > Add > Controller > API > „API Controller with read/write actions”. A neve adja az útvonalat: a `TermekekController` útvonala `api/termekek`, a `KonyvekController` útvonala `api/konyvek` lesz, ezt **pontosan a feladatlapról** nézem ki. A Store-t a konstruktorban kapja meg. Eltérő útvonalnál (például `api/termekekByAr/{ar}`) külön controllert írok `[Route("api")]` sorral, a metódus fölé pedig `[HttpGet("termekekByAr/{ar}")]` kerül.

```csharp
[Route("api/[controller]")]
[ApiController]
public class TermekekController : ControllerBase
{
    readonly ITermekStore _store;
    public TermekekController(ITermekStore store)
    {
        _store = store;
    }
```

### GET végpontok

A sablon kész metódusait írom át. Az első az összes adatot adja vissza, a listából a .NET magától csinál JSON-t. A másodiknál a `{id}` és a metódus id paramétere ugyanaz a szó. Ha az azonosító szöveg, int helyett `string id` kell. Ha nincs találat, `NotFound()`, vagyis 404 a válasz, különben `Ok()` az adattal, ez a 200. A kategóriák listájához a Store-ba egy `_adat.Values.Select(x => x.Kategoria).Distinct().Order()` sort írok, a visszatérési típusa `IEnumerable<string>`.

```csharp
[HttpGet]
public IEnumerable<Termek> Get() => _store.GetAll();

[HttpGet("{id}")]
public IActionResult Get(int id)
{
    var t = _store.GetById(id);
    if (t == null) return NotFound();
    return Ok(t);
}
```

### POST végpont

Az új elem JSON-ként érkezik a kérés törzsében (`[FromBody]`), a .NET pedig objektumot csinál belőle. Ha hibás a JSON, vagy szöveg van egy szám helyén, magától 400-at küld. A többit az `AddNew` ellenőrzi, ha hamisat ad, `BadRequest()` a válasz, ez is 400. A sablonban a metódus `void`, a paramétere `string value`, ezeket átírom `IActionResult`-ra és `Termek uj`-ra. Automatikus ID-nál a válaszban már az új ID van, ezzel rögtön kipróbálom a GET-et is.

```csharp
[HttpPost]
public IActionResult Post([FromBody] Termek uj)
{
    if (!_store.AddNew(uj)) return BadRequest();
    return Ok(uj);
}
```

### PUT és DELETE (csak ha kéri a feladat)

A PUT egy meglévő elemet cserél le, a fejléce `Put(int id, [FromBody] Termek uj)`: az ID az útvonalból, az új adatok a kérés törzséből jönnek. A controllerben először a `GetById`-val megnézem, van-e ilyen elem. Ha nincs, `NotFound()`, ha az `Update` hamis, `BadRequest()` a válasz. Az `uj.Id = id` sor miatt marad meg az eredeti ID. A törlés a Store-ban egy sor: `public bool Delete(int id) => _adat.Remove(id);`, hamisnál `NotFound()`. A két metódus fölé `[HttpPut("{id}")]` és `[HttpDelete("{id}")]` kell.

```csharp
public bool Update(int id, Termek uj)
{
    if (!_adat.ContainsKey(id) || string.IsNullOrEmpty(uj.Nev) || uj.Ar <= 0)
        return false;
    uj.Id = id;
    _adat[id] = uj;
    return true;
}
```

## 4. API Test

Elindítom az Api projektet a http profillal, és a böngészőben megnyitom a **`http://localhost:PORT/swagger`** címet. A portot az Api projekt `Properties/launchSettings.json` fájljában találom, az `applicationUrl` sorban. **Nem kötelező szám helyére null-t írok** idézőjel nélkül, mert a `""` 400-as hibát ad. POST után GET-tel megnézem az új elemet. Kipróbálok nem létező és foglalt ID-t is.

**Bruno:** ha Kiss Renáta tanárnő engedi, Swagger helyett ezt is használhatom, olyan, mint a videóban a REST API Client. Kiválasztom a metódust, beírom a címet a porttal, POST-nál és PUT-nál a Body fülön JSON-t adok meg. A tokent az Auth fülön, Bearer Tokenként küldöm.

## 5. RestApiHandler

A kliensek **nem olvashatják be a CSV-t**, ezért a Libbe írok egy `public class RestApiHandler : ITermekStore` osztályt. Ugyanazok a metódusai, mint a Store-nak, de az adatokat HTTP-kéréssel szerzi meg az API-tól, ahogy a konzolos videó is mutatta. A `System.Text` és a `System.Text.Json` using kell hozzá. A `BaseAddress` végére teszek perjelet, a kérések elejére nem. Az `opciok` azért kell, mert a JSON-ban kisbetűvel kezdődnek a nevek, nálam meg naggyal. Ha rossz az útvonal, üres listát kapok.

```csharp
HttpClient client = new() { BaseAddress = new Uri("http://localhost:5199/") };
JsonSerializerOptions opciok = new() { PropertyNameCaseInsensitive = true };

public IEnumerable<Termek> GetAll()
{
    var res = client.GetAsync("api/termekek").Result;
    if (!res.IsSuccessStatusCode) return [];
    string body = res.Content.ReadAsStringAsync().Result;
    return JsonSerializer.Deserialize<Termek[]>(body, opciok) ?? [];
}
```

A `.Result` (a videóban is ez volt) megvárja a választ, így nem kell await, és a metódusok fejléce ugyanaz marad, mint az interfészben. A `GetById` majdnem ugyanilyen, de egyetlen elemet ad vissza, ezért a `Deserialize` típusa itt `Termek`, tömb nélkül. Ha nincs ilyen ID, az API 404-et küld, ebből lesz a null. Szöveges ID-nál `string id` a paraméter. Üres szöveggel nem szabad meghívni, mert akkor az egész listát kapnám vissza, és kivétel lenne belőle, ezt a kliensben nézem meg.

```csharp
public Termek? GetById(int id)
{
    var res = client.GetAsync("api/termekek/" + id).Result;
    if (!res.IsSuccessStatusCode) return null;
    string body = res.Content.ReadAsStringAsync().Result;
    return JsonSerializer.Deserialize<Termek>(body, opciok);
}
```

Felvitelnél fordítva megy: az objektumból a `Serialize` csinál JSON-t. A `StringContent`-nek meg kell adni az `application/json` típust, különben 415-ös hibát kapok. Ha az interfészben van `Update` és `Delete` is, azokat itt is meg kell írni, különben nem fordul le a program. Az `Update` ugyanilyen, csak `PutAsync` kell bele, és az útvonal végére az ID. A `Delete`-be `DeleteAsync` kell, szintén az ID-val, tartalom nélkül. A választ ezeknél nem olvasom ki, elég, hogy sikeres volt-e.

```csharp
public bool AddNew(Termek uj)
{
    var tartalom = new StringContent(JsonSerializer.Serialize(uj),
        Encoding.UTF8, "application/json");
    return client.PostAsync("api/termekek", tartalom).Result.IsSuccessStatusCode;
}
```

## 6. Console

Itt már csak a handlert használom, elég a `using Lib`. Ha nem fut az API, kivételt kapok, ezt fogja meg a try-catch. A lista a try elé kerül, különben utána nem látszik. Az ID-t a `GetById`-val keresem, mert a listán használt `Find`-ra nem jár pont. Az `int.TryParse` miatt betűtől sem áll le a program. **Szöveges ID-nál** a beolvasás `string id = (Console.ReadLine() ?? "").Trim();`, és üres ID-ra nem hívom meg a `GetById`-t. A kiírások elé kell a feladat sorszáma is. Ékezetekhez: `Console.OutputEncoding = System.Text.Encoding.UTF8`.

```csharp
ITermekStore api = new RestApiHandler();
List<Termek> lista = [];
try { lista = api.GetAll().ToList(); }
catch { Console.WriteLine("Nem érhető el az API!"); return; }

int.TryParse(Console.ReadLine(), out int id);
var talalat = api.GetById(id);
Console.WriteLine(talalat?.ToString() ?? "\tNincs ilyen ID!");
```

**Számolás LINQ-val:** a legnagyobb értékhez több elem is tartozhat, ezért a Max után Where kell.

- A „melyikhez hány tartozik” mindig `GroupBy`: a `g.Key` a csoport neve, a `g.Count()` a darabszáma. Ha csak a legalább 2 elemű csoportok kellenek, a `GroupBy` után írok egy Where-t.
- Rendezéshez `OrderBy` kell, a csoport legolcsóbb eleme a `g.OrderBy(x => x.Ar).First()`.
- Ha csoportonként van helyezés, a `Where(x => x.Helyezes == 1)` adja a győzteseket.
- Ha egy szűrés üres, azt is kiírom, mert nem biztos, hogy hiba.

```csharp
int osszeg = lista.Sum(x => x.Ar);
int darab = lista.Count(x => x.Kategoria == "Papír");
int max = lista.Max(x => x.Ar);
var legdragabbak = lista.Where(x => x.Ar == max);
var kategoriak = lista.Select(x => x.Kategoria).Distinct().Order();

foreach (var g in lista.GroupBy(x => x.Kategoria).Where(g => g.Count() >= 2))
    Console.WriteLine($"\t{g.Key}: {g.Count()} db");
```

## 7. WPF

### Az űrlap

A Window `Title` szövegét átírom a feladathoz illőre. Az ablakba egy `StackPanel` kerül, abba minden adathoz egy Label és egy `TextBox`, a listából választható adathoz `ComboBox`, a végére egy Button. A nem kötelező mező Labeljébe ezt is beleírom. Amit a kódból el akarok érni, annak `x:Name`-et adok, mint az előző feladatokban, a lista viszont `{Binding}`-gal kapja az adatait, mert azért külön pont jár. Rádiógombnál (például nemhez) két `RadioButton` kap azonos `GroupName` értéket, és a kódban az `IsChecked == true` a feltétel.

```xml
<Label Content="Név:" />
<TextBox x:Name="nevBox" />
<Label Content="Kategória:" />
<ComboBox x:Name="katCombo" ItemsSource="{Binding Kategoriak}" />
<Button Content="Felvitel" Margin="0,10,0,0" Click="Felvitel_Click" />
```

### ViewModel: a lista feltöltése

A Gui projektbe írok egy `public class MainWindowViewModel` osztályt. Ebben van a `public ITermekStore api = new RestApiHandler();` és a `public List<Termek> lista = [];`, plusz az alábbi kód. Az `ObservableCollection` magától frissíti a `ComboBox`-ot. A `MainWindow` osztályba mezőnek jön a `MainWindowViewModel vm = new();`, a konstruktorba az `InitializeComponent()` után a `DataContext = vm;`, e nélkül üres a lista. Utána jön a `vm.Betolt()`, try-catch-ben, hogy leállított API-nál is elinduljon.

```csharp
public ObservableCollection<string> Kategoriak { get; } = [];

public void Betolt()
{
    lista = api.GetAll().ToList();
    Kategoriak.Clear();
    foreach (var k in lista.Select(x => x.Kategoria).Distinct().Order())
        Kategoriak.Add(k);
}
```

### Két egymástól függő lista (ha kéri a feladat)

Ha az első listában választott kategória szűri a másodikat, az első `ComboBox` tagjébe `SelectionChanged="Kat_Valtozott"` kell. A második neve `termekCombo`, ebbe `DisplayMemberPath="Nev"` kerül, így a nevek látszanak benne. Ha a második lista tölti ki a mezőket, ahhoz is írok egy `SelectionChanged` metódust. Ennek az első sora `if (termekCombo.SelectedItem == null) return;`, mert kategóriaváltáskor null lesz, és leállna a program. Utána jön például a `nevBox.Text = ((Termek)termekCombo.SelectedItem).Nev;`.

```csharp
private void Kat_Valtozott(object sender, SelectionChangedEventArgs e)
{
    string? kat = (string?)katCombo.SelectedItem;
    termekCombo.ItemsSource = vm.lista.Where(x => x.Kategoria == kat).ToList();
}
```

### Ellenőrzés (ha kéri a feladat)

**Amit a feladatlap felsorol, azt mind ellenőrzöm**, mert az ellenőrzésért, a hibaüzenetért és az API oldali ellenőrzésért (`AddNew`) is jár pont. A többi csak akkor jön, ha maradt időm. Ez a `Felvitel_Click` eleje. Hibánál `MessageBox`, majd return, így több hibánál is csak egy üzenet jelenik meg. Az utolsó három sor a nem kötelező mezőé: ha üres, null marad. Időnél akkor rossz az adat, ha `!TimeSpan.TryParse(idoBox.Text, out var ido) || ido.Days > 0`. A `TryParse` ugyanis az „5” szöveget 5 napnak veszi.

```csharp
if (nevBox.Text == "" || katCombo.SelectedItem == null)
{ MessageBox.Show("Tölts ki minden kötelező mezőt!"); return; }

if (!int.TryParse(idBox.Text, out int id) || !int.TryParse(arBox.Text, out int ar))
{ MessageBox.Show("Az ID és az ár csak szám lehet!"); return; }

int? akcio = int.TryParse(akcioBox.Text, out int szam) ? szam : null;
if (akcioBox.Text != "" && akcio == null)
{ MessageBox.Show("Az akciós ár csak szám lehet!"); return; }
```

### Felvitel

Ez a `Felvitel_Click` vége, ugyanolyan try-catch-ben, mint a `vm.Betolt()` hívása. Ha a `GetById` talál valamit, foglalt az ID. Ha más mezőnek kell egyedinek lennie, a feltétel `vm.lista.Any(x => x.Nev == nevBox.Text)`. A `ComboBox` kiválasztott eleme object típusú, ezért kell elé a `(string)`, számoknál az `(int)`. Az `AddNew` igazat ad, ha az API elfogadta az adatot. Foglalt ID-ra vagy hiányzó névre hamis jön vissza. A végén a `Betolt()` újra lekéri a listát, így az új elem is benne lesz.

```csharp
if (vm.api.GetById(id) != null)
{ MessageBox.Show("Ilyen ID már van!"); return; }

var uj = new Termek { Id = id, Nev = nevBox.Text, Ar = ar, AkciosAr = akcio,
    Kategoria = (string)katCombo.SelectedItem };
MessageBox.Show(vm.api.AddNew(uj) ? "Sikeres felvitel!" : "Hiba!");
vm.Betolt();
```

## 8. Belépés tokennel (JWT), ha kéri a feladat

### Beállítás

Belépés után a felhasználó kap egy aláírt szöveget (tokent), ezt küldi el minden kérésnél. A csomag: **`Microsoft.AspNetCore.Authentication.JwtBearer`**. A Version listában **a .NET-tel egyező főverziót** választok (.NET 10-hez 10.x, .NET 11-hez 11.x), különben nem települ. A titkos kulcs az `appsettings.json`-ba kerül: `"Jwt": { "Key": "..." }`, és **legalább 32 karakter**, mert rövidebbnél a login 500-as hibát ad. Az alábbi sorok a `Build()` elé jönnek. A `Build()` után, még a `MapControllers()` elé jön az `app.UseAuthentication()` és az `app.UseAuthorization()`, ebben a sorrendben.

```csharp
string kulcs = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o => o.TokenValidationParameters = new()
    {
        ValidateIssuer = false, ValidateAudience = false,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(kulcs))
    });
builder.Services.AddAuthorization();
```

### Login és a token elkészítése

A login egy külön `LoginController`, az útvonala `api/login`. A konstruktorában az `IConfiguration config` paramétert kapja meg, ezt a `_config` mezőbe teszem, ebből olvasom ki a kulcsot.

- A POST paramétere egy record az osztály fölött: `public record BelepesAdat(string Nev, string Jelszo);`
- A metódus (`Post([FromBody] BelepesAdat b)`) az ellenőrzéssel kezdődik: ha rossz a név vagy a jelszó, `return Unauthorized();`. Utána jön az alábbi kód, a legvégére meg `return Ok(new JwtSecurityTokenHandler().WriteToken(token));` kerül.
- A tokent bárki el tudja olvasni, ezért jelszót sosem teszek bele.

```csharp
var kulcs = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
var claims = new[]
{
    new Claim(ClaimTypes.Name, b.Nev), new Claim(ClaimTypes.Role, "Admin")
};
var token = new JwtSecurityToken(
    claims: claims,
    expires: DateTime.Now.AddMinutes(15),
    signingCredentials: new SigningCredentials(kulcs, SecurityAlgorithms.HmacSha256));
```

### Védett végpontok

- A metódus fölé írt `[Authorize]` miatt csak belépve lehet hívni a végpontot.
- Ha csak az admin hívhatja, a metódus elején megnézem a tokenben lévő szerepet: `if (!User.Claims.Any(x => x.Type == ClaimTypes.Role && x.Value == "Admin")) return Forbid();`
- 401 = nincs, hibás vagy lejárt a token, 403 = nincs hozzá jogosultság. A Swagger alapból nem tud tokent küldeni, ezért a belépést Brunóban próbálom ki (4. pont).

## 9. Gyakori hibák

A Visual Studio előbb-utóbb a legtöbb hibánál kiírja, mi a baj, de ezekre külön is figyelek:

| Hiba | Megoldás |
|---|---|
| Kivétel a kliensben | nem fut az API, rossz a port, vagy üres az ID |
| Üres lista a kliensben | rossz az útvonal, vagy nincs `DataContext` |
| 500-as hiba minden kérésre | nincs ott vagy hibás a CSV, vagy nincs `AddSingleton` |
| Nem találja a `TermekStore` osztályt | hiányzik a `using Api` a `Program.cs` elejéről |
| A GUI üzenet nélkül bezárul | hiányzik a try-catch, vagy a `SelectedItem` null (7. pont) |
| 404 minden kérésre | elírt controllernév, vagy nincs `MapControllers()` |
| Üres vagy 0 értékek a kliensben | hiányzik az `opciok` a `Deserialize`-ból |

## 10. Ellenőrzőlista beadás előtt

- Az útvonalak betűre egyeznek a feladatlappal, és Swaggerben működik minden végpont.
- A kiírások előtt ott a feladat sorszáma, a `ComboBox` rendezett.
- Minden projekt lefordul és elindul. Ha a Lib hibás, a többi fordulásáért sem jár pont.
- A GUI minden ellenőrzést tud, amit a feladatlap kér, és felviszi a hiányzó adatsort.
- Ha maradt időm: extra ellenőrzések, konzol üres ID-val, GUI leállított API-val.
