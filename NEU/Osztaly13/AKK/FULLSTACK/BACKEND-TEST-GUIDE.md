# Backend test guide (Laravel API)

Built from the last three Fullstack tasks. All three are the **same shape**: two or three tables with 1:N relations, models, a Swagger file, routes, FormRequest validation, Resources, and a controller per table.

| Task | PDF | What it adds on top of the basics |
|---|---|---|
| Felhőkarcolók | `26-1116-1122_Felhokarcolok/skyscrapers-laravel-api-feladat.pdf` | No timestamps, seeder order, `whereNumber` |
| BuckMe (Bank) | `26-1123-1129_Bank/task-buckme-back13-c.pdf` | Two FKs to the **same** table, enum, `with()` nested relations, **DB transaction + lock** |
| Teák | `26-1130-1206_Teak/teas-laravel-api-bugfix-feladat.pdf` | SoftDeletes, extra route (`maxprice`), query-string filter |

Expect the test to be one of these mixed together. Each numbered point in the PDF is worth points on its own, so do them in order and skip what you're stuck on.

---

## 1. Things you must be able to write from memory

### 1.1 Setup (first 5 minutes)

```bash
# .env.example: DB_DATABASE=teas  (whatever the PDF says), then copy to .env
just init --seed            # or: php artisan migrate:fresh --seed
php artisan make:model Tea -mcrR --api     # model + migration + api controller + requests + resource
php artisan make:request TeaRequest        # if you want one request for store+update
php artisan make:resource TeaResource
php artisan install:api                    # only if routes/api.php is missing
php artisan route:list --path=api          # check names + URIs against the PDF table
```

Copy the given seeders into `database/seeders/`.

### 1.2 Migrations: the type table → code

| PDF says | Code |
|---|---|
| Egész [AI,PK] | `$table->id();` |
| Egész [FK] → brands | `$table->foreignId('brand_id')->constrained();` |
| FK whose name ≠ table (`sender_account_id` → accounts) | `$table->foreignId('sender_account_id')->constrained('accounts');` |
| Szöveg (max 80) | `$table->string('name', 80);` |
| Szöveg (pontosan 2 / 4 karakter) | `$table->char('country_code', 2);` (or `string(..., 2)`) |
| …, NULL / opcionális | `->nullable()` |
| Egész | `$table->integer('qty');` |
| Valós | `$table->double('height');` (or `float`) |
| Decimális (alapértelmezetten 0) | `$table->decimal('balance', 15, 2)->default(0);` |
| Dátum | `$table->date('birth_date');` |
| Dátum és idő | `$table->dateTime('transaction_at');` |
| Enum (a, b, c) | `$table->enum('type', ['checking', 'traditional savings', 'family savings']);` |
| created_at + updated_at | `$table->timestamps();` |
| deleted_at / SoftDelete | `$table->softDeletes();` |
| "ne tartalmazzon időbélyeget" | just **leave out** `timestamps()` |

Order matters: the parent table (`brands`, `clients`, `cities`) must have an **earlier** migration file name than the child.

**Spell the column exactly as the PDF.** Your Bank migration has `transactions_at` but the PDF says `transaction_at`. That loses the point and breaks the seeder.

### 1.3 Seeder order

```php
// DatabaseSeeder::run()
$this->call([
    BrandSeeder::class,   // parent first
    TeaSeeder::class,
]);
```

"A CitySeeder után fusson le a SkyscraperSeeder" = this, nothing else.

### 1.4 Models

```php
use Illuminate\Database\Eloquent\SoftDeletes;

class Tea extends Model
{
    use SoftDeletes;                       // only if the table has deleted_at

    protected $fillable = ['brand_id', 'name', 'range', 'format', 'qty', 'unit', 'price'];
    // public $timestamps = false;         // when the table has no created_at/updated_at

    public function brand(): BelongsTo
    {
        return $this->belongsTo(Brand::class);
    }
}

class Brand extends Model
{
    public $timestamps = false;
    protected $fillable = ['name', 'slug', 'image', 'since', 'country'];

    public function teas(): HasMany
    {
        return $this->hasMany(Tea::class);
    }
}
```

Two FKs to the same table (Bank). The second argument is the FK column:

```php
// Account
public function client(): BelongsTo           { return $this->belongsTo(Client::class); }
public function sentTransactions(): HasMany     { return $this->hasMany(Transaction::class, 'sender_account_id'); }
public function receivedTransactions(): HasMany { return $this->hasMany(Transaction::class, 'recipient_account_id'); }

// Transaction
public $timestamps = false;
public function senderAccount(): BelongsTo    { return $this->belongsTo(Account::class, 'sender_account_id'); }
public function recipientAccount(): BelongsTo { return $this->belongsTo(Account::class, 'recipient_account_id'); }
```

**The function names are graded.** The PDF says `sentTransactions` / `receivedTransactions`; your Bank code has `sentTransaction` / `receiveTransaction`.

Checklist per model: `$fillable` (or `#[Fillable(...)]`), `$timestamps = false` if needed, `SoftDeletes` if needed, relations named exactly like the PDF.

### 1.5 Routes

Easiest way that matches the usual PDF table (names `teas.index`, `teas.store`, …):

```php
Route::get('teas/maxprice', [TeaController::class, 'maxprice'])->name('teas.maxprice'); // extra routes BEFORE apiResource
Route::apiResource('teas', TeaController::class)->whereNumber('tea');

Route::apiResources([
    'clients'  => ClientController::class,
    'accounts' => AccountController::class,
]);
Route::apiResource('transactions', TransactionController::class)->only(['index', 'store', 'show']);
```

- "az azonosító csak szám lehet" → `->whereNumber('tea')` (the name is the `{tea}` parameter).
- If the PDF's names are **singular** but the URI is plural (Felhőkarcolók: `skyscraper.index` on `/api/skyscrapers`), add `->names('skyscraper')`:
  ```php
  Route::apiResource('skyscrapers', SkyscraperController::class)->names('skyscraper')->whereNumber('skyscraper');
  ```
- Always check with `php artisan route:list --path=api`.

**Your Bank routes don't run**: `Route::get([...])` and `Route::get('transactions', Controller::class)->except(...)` are not valid. Use `apiResources` / `apiResource` as above.

### 1.6 Validation (FormRequest)

```php
public function authorize(): bool { return true; }   // forgetting this = 403 on every request

public function rules(): array
{
    return [
        'brand_id' => ['required', 'integer', 'min:1', 'exists:brands,id'],
        'name'     => ['required', 'string', 'min:2', 'max:87'],
        'format'   => ['nullable', 'string', 'max:7'],
        'height'   => ['required', 'numeric', 'between:140,1000'],
        'stories'  => ['nullable', 'integer', 'between:25,300'],
        'country_code' => ['required', 'string', 'size:2'],
        'birth_date'   => ['required', 'date_format:Y-m-d'],
        'type'     => ['required', 'string', 'in:checking,traditional savings,family savings'],
        'amount'   => ['required', 'numeric', 'min:0'],
        'recipient_account_id' => ['required', 'exists:accounts,id', 'different:sender_account_id'],
    ];
}
```

PDF phrase → rule:

| PDF | Rule |
|---|---|
| kötelező | `required` |
| opcionális | `nullable` |
| csak szöveg / szám / egész szám | `string` / `numeric` / `integer` |
| legfeljebb N karakter | `max:N` (with `string`) |
| legalább N karakter | `min:N` |
| pontosan N karakter | `size:N` |
| N és M közötti szám | `between:N,M` (with `numeric`/`integer`) |
| nem lehet negatív | `min:0` |
| szerepel a X tábla id oszlopában | `exists:x,id` |
| csak ezeket veheti fel | `in:a,b,c` (or `Rule::in([...])`) |
| Y-m-d formátum | `date_format:Y-m-d` |
| nem egyezhet meg a másikkal | `different:other_field` |
| "nem lehet több, mint amit az adatbázis el tud tárolni" | `max:` = the column length from the migration |

If store and update have the same rules, one `TeaRequest` for both is fine.

### 1.7 Resources

```php
public function toArray(Request $request): array
{
    return [
        'id'   => $this->id,
        'name' => $this->name,
        'city' => new CityResource($this->whenLoaded('city')),                 // single relation
        'accounts' => AccountResource::collection($this->whenLoaded('accounts')), // many
    ];
}
```

Look at the Swagger example response and copy the keys **in the same order**. If the Swagger shows `brand_id` and no nested object, don't nest. `parent::toArray($request)` is fine when the Swagger shows every column as is.

### 1.8 Controller: the full CRUD pattern

```php
public function index()
{
    return SkyscraperResource::collection(Skyscraper::with('city')->get());
}

public function store(StoreSkyscraperRequest $request)
{
    $skyscraper = Skyscraper::create($request->validated());
    return new SkyscraperResource($skyscraper->load('city'));   // 201 automatically
}

public function show(Skyscraper $skyscraper)
{
    return new SkyscraperResource($skyscraper->load('city'));
}

public function update(UpdateSkyscraperRequest $request, Skyscraper $skyscraper)
{
    $skyscraper->update($request->validated());
    return new SkyscraperResource($skyscraper->load('city'));
}

public function destroy(Skyscraper $skyscraper)
{
    $skyscraper->delete();
    return response()->noContent();   // 204
}
```

Typical mistakes (all of these were in your Bank code before it was finished):

| Wrong | Right |
|---|---|
| `Account::query()` returned to a Resource | `Account::with(...)->get()` (a query must be run with `get()`) |
| `Client::update($data)` in `store` | `Client::create($data)` |
| `new ClientResource($client->validated())` | `new ClientResource($client->load('accounts'))` |
| `$client->load('accounts')->get()` | `$client->load('accounts')` (`get()` on a model returns **every** row) |
| `#[Fillable(... 'snn_last_4_digits')]` | `ssn_last_4_digits` (a typo here silently drops the field) |

Validation failures and "not found" are automatic: a FormRequest returns **422** with the errors, route model binding returns **404**. You don't write that code, but the PDF's "tájékoztassa a felhasználót a hibáról" is satisfied by it. Send requests with `Accept: application/json`, otherwise Laravel redirects instead of returning 422.

### 1.9 Nested eager loading (Bank)

"A számláról indított tranzakciók, azok fogadó számlájával és annak tulajdonosával együtt":

```php
Account::with([
    'client',
    'sentTransactions.recipientAccount.client',
    'receivedTransactions.senderAccount.client',
])->get();

Transaction::with(['senderAccount.client', 'recipientAccount.client'])->get();
```

The dot chains relations. Use the same array with `->load([...])` in `show`, `store`, `update`.

---

## 2. The three "extra" topics

### 2.1 SoftDeletes (Teák)

1. Migration: `$table->softDeletes();`
2. Model: `use SoftDeletes;`
3. `delete()` now fills `deleted_at` instead of removing the row, and normal queries hide those rows automatically. Nothing else to do.

### 2.2 Query-string filter (Teák `?format=bottle`)

```php
public function index(Request $request)
{
    $teas = Tea::query();

    if ($request->filled('format')) {              // "csak akkor, ha nem üres"
        $teas->where('format', $request->query('format'));
    }

    return TeaResource::collection($teas->get());
}
```

`filled()` is false for a missing **or** empty parameter, so it covers "ha nem üres". Swagger says an unknown value gives an empty list, which `where` already does. If the PDF instead says an unknown value must be rejected, add `$request->validate(['format' => ['nullable', 'in:tea bag,bottle,can']]);`.

Other filters you might get: `where('x', '>=', $v)`, `where('name', 'like', "%$v%")`, `orderBy($col, 'desc')`, `->limit($n)`.

### 2.3 Aggregate route (Teák `maxprice`)

```php
public function maxprice()
{
    return ['data' => Tea::max('price')];        // {"data":"949"}
}
```

Others with the same shape: `Tea::min()`, `avg()`, `sum()`, `count()`. Register the route **before** `apiResource('teas', …)`, or the `whereNumber` on `{tea}` has to stop `maxprice` from being read as an id.

### 2.4 DB transaction + locking (Bank transfer)

This is the hardest point in the three PDFs and is still empty in your code. Learn it.

```php
use Illuminate\Support\Facades\DB;

public function store(StoreTransactionRequest $request)
{
    $data = $request->validated();

    $transaction = DB::transaction(function () use ($data) {
        // lock both rows so two parallel transfers can't both spend the same money
        $sender    = Account::lockForUpdate()->findOrFail($data['sender_account_id']);
        $recipient = Account::lockForUpdate()->findOrFail($data['recipient_account_id']);

        if ($sender->balance < $data['amount']) {
            abort(422, 'Nincs elegendő fedezet a számlán.');   // throwing rolls everything back
        }

        $sender->decrement('balance', $data['amount']);
        $recipient->increment('balance', $data['amount']);

        return Transaction::create([...$data, 'transaction_at' => now()]);
    });

    return new TransactionResource(
        $transaction->load(['senderAccount.client', 'recipientAccount.client'])
    );
}
```

Map to the PDF: i. `now()`, ii.–iii. the `if` + `abort`, iv. `decrement`/`increment`, v. `DB::transaction`, vi. `lockForUpdate()`, vii. the `load` + Resource.

---

## 3. Study order for tonight

1. **Redo the Bank task.** It contains every topic. The finished, tested solution is in `26-1123-1129_Bank/solti_csongor_bank/backend`. Clone a fresh base, write it again from the PDF, and compare. Write `TransactionController@store` (section 2.4) without looking. If that works in Swagger, you're ready.
2. Rewrite Teák from an empty `fullstack2627` clone with only the PDF open. Time yourself; aim for under an hour.
3. Memorise the two tables (1.2 migrations, 1.6 validation). Most points come from typing those correctly.
4. Practise `php artisan route:list --path=api` and comparing it line by line with the PDF table.

## 4. Test-day checklist

- [ ] DB name in `.env.example` **and** `.env`
- [ ] Seeders copied, called in parent → child order
- [ ] Column names and lengths exactly as in the PDF
- [ ] `$fillable`, `$timestamps = false`, `SoftDeletes` where needed
- [ ] Relation function names exactly as in the PDF
- [ ] `authorize()` returns `true`
- [ ] Route names match (`route:list`), `whereNumber` on ids
- [ ] `index` uses `->get()`, `store` uses `create`, every `show/store/update` loads the relations the PDF lists
- [ ] Resource keys match the Swagger example
- [ ] `php artisan migrate:fresh --seed` runs without errors at the end
- [ ] Try each endpoint once in Swagger (`http://swagger.vm1.test`)

The frontend side (Axios, `defineModel`, `defineEmits`, pages) is in [FRONTEND-TEST-GUIDE.md](FRONTEND-TEST-GUIDE.md). The Karakterek PDF from the same week is a frontend task.
