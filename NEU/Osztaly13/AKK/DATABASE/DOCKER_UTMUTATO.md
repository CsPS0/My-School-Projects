# Docker MySQL – gyors útmutató (dolgozatra)

1. [Indítás](#1-indítás-3-parancs)
2. [Parancsok](#2-parancsok-a-mysql-promptban)
3. [Felhasználókezelés](#3-felhasználókezelés)
   - [Jogok](#melyik-jog-kell)
   - [Létrehozás](#létrehozás-és-jogok-a-jelszó--a-név)
   - [Host](#honnan-léphet-be-kassza)
   - [Szerepkör](#szerepkör-azaz-csoport-autóbérlések)
   - [USER()](#a-bejelentkezett-felhasználó-iskola-kassza)
   - [Tesztelés](#belépés-és-a-jogok-tesztelése)
   - [Módosítás, törlés](#módosítás-és-törlés-kiegészítés-az-eddigi-feladatokban-nem-kellett)
4. [Feladatok](#4-a-három-legutóbbi-feladat)
   - [Car-Rental](#car-rental-autókölcsönző)
   - [Telekommunikáció, Biztosítások](#telekommunikáció-és-biztosítások)
5. [Hibák](#5-gyakori-hibák)
6. [Takarítás](#6-takarítás)

## 1. Indítás (3 parancs)

```bash
cd "NEU/Osztaly13/AKK/DATABASE/<feladat-mappa>"
docker run --name db -e MYSQL_ROOT_PASSWORD=jelszo -v "$(pwd):/feladat" -d mysql:latest
docker exec -it db mysql -u root -p
```

- Jelszó: `jelszo`.
- Ha a `docker exec` hibát ad, várj 10–20 másodpercet, a MySQL még indul.
- PowerShellben `$(pwd)` helyett `${PWD}` kell.
- Ha a feladat egy `sql` mappát kér `/sql` néven: `-v "$(pwd)/sql:/sql"`.
- MariaDB-hez: `mariadb:latest` és `MARIADB_ROOT_PASSWORD`.

## 2. Parancsok a `mysql>` promptban

| Mit | Parancs |
| :--- | :--- |
| Adatbázisok listája | `SHOW DATABASES;` |
| Új adatbázis | `CREATE DATABASE autokolcsonzo;` |
| Magyar ékezetekkel | `CREATE DATABASE biztositasok DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;` |
| Alapértelmezett adatbázis | `USE autokolcsonzo;` |
| Táblák listája (nézettel együtt) | `SHOW TABLES;` |
| Tábla szerkezete | `DESCRIBE autok;` |
| SQL fájl futtatása | `SOURCE /sql/autok-table.sql;` |
| Nézet létrehozása | `CREATE VIEW nezet AS SELECT ...;` |
| Felhasználók listája | `SELECT user, host FROM mysql.user;` |
| Jogok megnézése | `SHOW GRANTS FOR 'anna'@'%';` |
| Ki vagyok? | `SELECT CURRENT_USER();` |
| Törlés | `DROP TABLE x;` / `DROP DATABASE x;` |
| Kilépés | `exit` |

**Aktuális időpont:** `NOW()`, például `VALUES (11, 'Kiss Peter', '2024-12-11 12:35:00', NOW());`.

## 3. Felhasználókezelés

Sorrend: adatbázis → táblák → nézetek → felhasználók → jogok. Mindezt **rootként** futtasd.

### Melyik jog kell?

| A feladat szövege | Jog |
| :--- | :--- |
| olvasni, megtekinteni, lekérdezni | `SELECT` |
| írni, beszúrni, felvenni | `INSERT` |
| módosítani | `UPDATE` |
| törölni | `DELETE` |
| írni, olvasni, plusz módosítani | `SELECT, INSERT, UPDATE` |
| adatbázist vagy táblát létrehozni | `CREATE` |
| tábla szerkezetét módosítani (`ALTER TABLE`) | `ALTER, CREATE, INSERT` |
| táblát átnevezni | régi tábla: `ALTER, DROP`, új tábla: `ALTER, CREATE, INSERT` |
| adatbázist, táblát vagy nézetet törölni, táblát kiüríteni (`TRUNCATE`) | `DROP` |
| indexet létrehozni vagy törölni | `INDEX` |
| idegen kulcsot létrehozni | `REFERENCES` a hivatkozott (szülő) táblára, és az `ALTER TABLE` vagy `CREATE TABLE` jogai |
| nézetet létrehozni | `CREATE VIEW`, és `SELECT` a felhasznált oszlopokra (`CREATE OR REPLACE VIEW` esetén `DROP` is) |
| nézet létrehozó kódját megnézni (`SHOW CREATE VIEW`) | `SHOW VIEW, SELECT` |
| triggert létrehozni, törölni | `TRIGGER` |
| tárolt eljárást vagy függvényt létrehozni | `CREATE ROUTINE` |
| tárolt eljárást vagy függvényt módosítani, törölni | `ALTER ROUTINE` |
| tárolt eljárást vagy függvényt futtatni | `EXECUTE` |
| időzített eseményt kezelni | `EVENT` |
| ideiglenes táblát létrehozni | `CREATE TEMPORARY TABLES` |
| táblákat zárolni (`LOCK TABLES`) | `LOCK TABLES, SELECT` |
| a saját jogait továbbadni | `GRANT OPTION` (a `GRANT` végére: `WITH GRANT OPTION`) |
| csak belépni, más jog nélkül | `USAGE` (a `CREATE USER` után ez az alap) |
| minden jog | `ALL PRIVILEGES` |

**Szerverszintű jogok.** Ezeket csak `ON *.*` után lehet megadni, például `GRANT CREATE USER ON *.* TO 'admin'@'%';`:

| Jog | Mire jó? |
| :--- | :--- |
| `CREATE USER` | Felhasználók létrehozása, módosítása, törlése, átnevezése; szerepkörök létrehozása, törlése |
| `CREATE ROLE` | Szerepkör létrehozása |
| `DROP ROLE` | Szerepkör törlése |
| `SHOW DATABASES` | Minden adatbázis nevének megjelenítése |
| `PROCESS` | Más felhasználók futó folyamatainak megtekintése (`SHOW PROCESSLIST`) |
| `FILE` | Fájlok olvasása és írása a szerveren |
| `RELOAD` | `FLUSH` műveletek |
| `SHUTDOWN` | A szerver leállítása |
| `CREATE TABLESPACE` | Táblaterek kezelése |
| `REPLICATION CLIENT` | A replikáció állapotának lekérdezése |
| `REPLICATION SLAVE` | A replika olvashatja a forrásszerver változásait |
| `SUPER` | Régi, elavult rendszergazdai jog; helyette dinamikus jogok vannak |

**Kivétel a `PROXY`:** ezzel egy felhasználó egy másik nevében léphet be. Nem adatbázisra vagy `*.*`-ra, hanem felhasználóra adható: `GRANT PROXY ON 'anna'@'%' TO 'peti'@'%';`. A működéséhez megfelelő hitelesítési beállítás is kell.

**Dinamikus jogok.** Ezek is csak `ON *.*` után adhatók meg. Verziótól és bővítményektől függenek, ezért lehet, hogy nálad nem mind létezik. A szervered teljes listája (minden típusú joggal): `SHOW PRIVILEGES;`.

| Terület | Jogok |
| :--- | :--- |
| Felhasználók, szerepkörök | `ROLE_ADMIN`, `SYSTEM_USER`, `APPLICATION_PASSWORD_ADMIN`, `AUTHENTICATION_POLICY_ADMIN`, `PASSWORDLESS_USER_ADMIN`, `SET_ANY_DEFINER`, `ALLOW_NONEXISTENT_DEFINER` |
| Kapcsolatok, erőforrások | `CONNECTION_ADMIN`, `SERVICE_CONNECTION_ADMIN`, `TP_CONNECTION_ADMIN`, `RESOURCE_GROUP_ADMIN`, `RESOURCE_GROUP_USER` |
| Beállítások | `SYSTEM_VARIABLES_ADMIN`, `SESSION_VARIABLES_ADMIN`, `PERSIST_RO_VARIABLES_ADMIN`, `SENSITIVE_VARIABLES_OBSERVER` |
| `FLUSH`, karbantartás | `FLUSH_OPTIMIZER_COSTS`, `FLUSH_PRIVILEGES`, `FLUSH_STATUS`, `FLUSH_TABLES`, `FLUSH_USER_RESOURCES`, `OPTIMIZE_LOCAL_TABLE`, `SHOW_ROUTINE`, `SKIP_QUERY_REWRITE`, `XA_RECOVER_ADMIN` |
| Mentés, napló, titkosítás | `BACKUP_ADMIN`, `CLONE_ADMIN`, `BINLOG_ADMIN`, `BINLOG_ENCRYPTION_ADMIN`, `ENCRYPTION_KEY_ADMIN`, `TABLE_ENCRYPTION_ADMIN`, `INNODB_REDO_LOG_ARCHIVE`, `INNODB_REDO_LOG_ENABLE`, `TELEMETRY_LOG_ADMIN` |
| Replikáció | `REPLICATION_APPLIER`, `REPLICATION_SLAVE_ADMIN`, `GROUP_REPLICATION_ADMIN`, `GROUP_REPLICATION_STREAM`, `TRANSACTION_GTID_TAG` |
| Bővítmények, NDB | `AUDIT_ADMIN`, `AUDIT_ABORT_EXEMPT`, `FIREWALL_ADMIN`, `FIREWALL_EXEMPT`, `FIREWALL_USER`, `MASKING_DICTIONARIES_ADMIN`, `VERSION_TOKEN_ADMIN`, `NDB_STORED_USER` |
| Csak az újabb, 9.x verziókban | `CREATE_SPATIAL_REFERENCE_SYSTEM`, `EXPORT_QUERY_RESULTS` (csak HeatWave), `MANAGE_DATA_MASKING_POLICY`, `OPTION_TRACKER_OBSERVER`, `OPTION_TRACKER_UPDATER` |

- **Egy oszlopra** csak `SELECT`, `INSERT`, `UPDATE` és `REFERENCES` adható: `GRANT SELECT (marka), UPDATE (ar_naponta) ON autokolcsonzo.autok TO 'anna'@'%';`.
- **Csak `adatbazis.*` vagy `*.*` után** adható, egy táblára nem: `CREATE ROUTINE`, `EVENT`, `CREATE TEMPORARY TABLES`, `LOCK TABLES`. Az `ALTER ROUTINE` és az `EXECUTE` egy eljárásra is adható: `GRANT EXECUTE ON PROCEDURE adatbazis.eljaras TO 'anna'@'%';`.
- **`DELETE` vagy `DROP`?** A `DELETE` a sorokat törli, a `DROP` az egész táblát. **`UPDATE` vagy `ALTER`?** Az `UPDATE` az adatokat módosítja, az `ALTER` a tábla szerkezetét.
- **`ALL PRIVILEGES`:** az adott szinten (`*.*`, `adatbazis.*` vagy `adatbazis.tabla`) megadható összes jog, a `GRANT OPTION` és a `PROXY` kivételével. Az `iskola.*`-ra adott `ALL PRIVILEGES` tehát szerverszintű jogot (pl. `CREATE USER`) nem ad.
- Csak azt a jogot add meg, amit a feladat kér. Az „írni, olvasni, módosítani” nem `ALL PRIVILEGES`, mert abban a `DELETE`, `ALTER` és `DROP` is benne van. (Az Iskola megoldásában az Admin `ALL PRIVILEGES` jogot kapott, ez több a kértnél.)
- **Hol érvényes:** `adatbazis.*` = minden tábla és nézet, `adatbazis.tabla` = egy tábla, `adatbazis.nezet` = egy nézet. A nézethez elég a nézetre adott `SELECT`, az alaptáblákhoz nem kell jog.
- A `WHERE`-t használó `UPDATE` és `DELETE` a feltételben szereplő oszlopokra `SELECT` jogot is kér. A Kassza felhasználói csak a kért jogokat kapják, ezért náluk ez `ERROR 1143` vagy `1142` hibát ad.

### Létrehozás és jogok (a jelszó = a név)

A `felhasznalok.sql` elején legyen `DROP USER IF EXISTS`, így a fájl újrafuttatható. Egy parancsban több felhasználó is megadható:

```sql
DROP USER IF EXISTS 'tulajdonos'@'%', 'anna'@'%', 'peti'@'%', 'penzugyes'@'%';

CREATE USER 'tulajdonos'@'%' IDENTIFIED BY 'tulajdonos';
CREATE USER 'anna'@'%' IDENTIFIED BY 'anna';
CREATE USER 'peti'@'%' IDENTIFIED BY 'peti';
CREATE USER 'penzugyes'@'%' IDENTIFIED BY 'penzugyes';

GRANT SELECT, INSERT, UPDATE ON autokolcsonzo.* TO 'tulajdonos'@'%';
GRANT SELECT, INSERT ON autokolcsonzo.kolcsonzesek TO 'anna'@'%', 'peti'@'%';
GRANT SELECT ON autokolcsonzo.kolcsonzesek_nezet TO 'penzugyes'@'%';
```

- `CREATE USER IF NOT EXISTS`: ha a felhasználó már létezik, nem ad hibát, de a jelszavát sem változtatja meg.
- `CREATE USER` és `GRANT` után nem kell `FLUSH PRIVILEGES`.
- Ha a felhasználót törlöd és újra létrehozod, a jogait is újra meg kell adni.

### Honnan léphet be? (Kassza)

A felhasználó neve és a hosztja együtt számít: `'nav'@'192.168.1.11'` és `'nav'@'%'` két külön felhasználó. A `GRANT`-ban ugyanazt a hosztot írd, mint a `CREATE USER`-ben.

| A feladat szövege | Host |
| :--- | :--- |
| bárhonnan, vagy nincs megadva | `'%'` |
| a 192.168.1.11 címről | `'192.168.1.11'` |
| a 192.168.0.* címekről | `'192.168.0.%'` |
| a 192.168.\*.\* címről | `'192.168.%.%'` |

A feladatban `*` van, az SQL-ben `%` kell.

```sql
CREATE USER 'nav'@'192.168.1.11' IDENTIFIED BY 'navUser2026';
GRANT SELECT ON kassza.havi_osszesites TO 'nav'@'192.168.1.11';

CREATE USER 'kasszaprogram'@'192.168.0.%' IDENTIFIED BY 'K4ssz4J3lsz0!';
GRANT INSERT, UPDATE ON kassza.blokk TO 'kasszaprogram'@'192.168.0.%';
GRANT INSERT ON kassza.cikk TO 'kasszaprogram'@'192.168.0.%';

CREATE USER 'kasszaadmin'@'192.168.%.%' IDENTIFIED BY 'adm1nPass++';
GRANT INSERT, UPDATE, DELETE ON kassza.blokk TO 'kasszaadmin'@'192.168.%.%';
GRANT INSERT, UPDATE, DELETE ON kassza.cikk TO 'kasszaadmin'@'192.168.%.%';
```

Ezekkel a felhasználókkal a fenti `docker exec` paranccsal nem tudsz belépni (`ERROR 1045`), mert az `localhost`-ról csatlakozik. Rootként ellenőrizd őket: `SHOW GRANTS FOR 'nav'@'192.168.1.11';`.

### Szerepkör, azaz csoport (Autóbérlések)

```sql
CREATE ROLE IF NOT EXISTS statisztika;
GRANT SELECT ON autoberlesek.kintlevo TO statisztika;
GRANT SELECT ON autoberlesek.gyarto_db TO statisztika;
GRANT SELECT ON autoberlesek.atlagfgoyasztas TO statisztika;
GRANT statisztika TO 'elemzo'@'%';
SET DEFAULT ROLE statisztika TO 'elemzo'@'%';
```

- **A `SET DEFAULT ROLE` nem maradhat ki.** MySQL-ben alapbeállítással nélküle a szerepkör belépéskor nem aktív, és az `elemzo` nem éri el a nézeteket. Ezután lépj be újra.
- A `SET DEFAULT ROLE ... TO` MySQL-szintaxis. MariaDB-ben `TO` helyett `FOR` kell.
- Aktív szerepkör (az `elemzo` felhasználóval): `SELECT CURRENT_ROLE();`.
- A szerepkör jogai (rootként): `SHOW GRANTS FOR 'elemzo'@'%' USING statisztika;`.

### A bejelentkezett felhasználó (Iskola, Kassza)

| Függvény | Mit ad vissza? |
| :--- | :--- |
| `USER()` | A belépő neve és a hely, ahonnan belépett, pl. `Dani@localhost` |
| `CURRENT_USER()` | Az a fiók, amelynek a jogai érvényesek, pl. `Dani@%` |
| `SUBSTRING_INDEX(USER(), '@', 1)` | Csak a név: `Dani` |

**Nézet, amelyben mindenki csak a saját sorait látja:**

```sql
CREATE VIEW jegyeim AS
SELECT *
FROM jegyek
WHERE diak = SUBSTRING_INDEX(USER(), '@', 1);

GRANT SELECT ON iskola.jegyeim TO 'Dani'@'%', 'Juci'@'%', 'Kati'@'%', 'Marci'@'%';
```

- Nézetben `USER()` kell: a `CURRENT_USER()` alapesetben a nézet létrehozóját (a rootot) adja vissza, nem a diákot.
- A diák csak a `jegyeim` nézetre kapjon jogot. Ha a `jegyek` táblára is kap, mindenki jegyét látja.

**A tanár nevének automatikus kitöltése** (tanárként belépve, az 1-es tantárgyhoz). A `beirva` értékét a `DEFAULT CURRENT_TIMESTAMP` tölti ki:

```sql
INSERT INTO jegyek (tantargy_id, jegy, diak, tanar)
VALUES (1, 5, 'Dani', SUBSTRING_INDEX(USER(), '@', 1));
```

**Automatikusan kitöltött oszlopok** a `CREATE TABLE`-ben. A `CURRENT_USER()` köré külön zárójel kell:

```sql
mod_ido DATETIME DEFAULT CURRENT_TIMESTAMP,
mod_user VARCHAR(100) DEFAULT (CURRENT_USER())
```

### Belépés és a jogok tesztelése

Új terminálban, vagy `exit` után:

```bash
docker exec -it db mysql -u anna -p autokolcsonzo
```

A `db` a konténer neve, az `anna` a felhasználó, az `autokolcsonzo` az adatbázis. A nagybetű is számít: `Admin` és `admin` két külön felhasználó.

1. `SELECT USER(), CURRENT_USER();`: jó felhasználóval léptél be?
2. `SHOW GRANTS;`: milyen jogaid vannak?
3. `SHOW TABLES;`: csak azok a táblák és nézetek látszanak, amelyekhez van jogod.
4. Próbálj ki egy engedélyezett és egy tiltott műveletet is. A tiltottnál az `ERROR 1142` a jó eredmény.

| Feladat | Kivel? | Teszt | Eredmény |
| :--- | :--- | :--- | :--- |
| Iskola | `Ilona` | `UPDATE jegyek SET jegy = 5;` | `ERROR 1142`: nem tud jegyet átírni |
| Iskola | `Dani` | `SELECT * FROM jegyeim;` | Csak a saját jegyei |
| Iskola | `Dani` | `SELECT * FROM jegyek;` | `ERROR 1142` |
| Car-Rental | `penzugyes` | `SELECT * FROM kolcsonzesek_nezet;` | Működik |
| Car-Rental | `anna` | `SELECT * FROM autok;` | `ERROR 1142` |
| Autóbérlések | `elemzo` | `SHOW TABLES;` | `atlagfgoyasztas`, `gyarto_db`, `kintlevo` |
| Autóbérlések | `admin` | `ALTER TABLE autok ADD COLUMN minosites VARCHAR(10) DEFAULT 'kiváló';` | `ERROR 1142`: lépj vissza rootként, és ott futtasd |

**Vigyázz:** rootként ne futtasd az `UPDATE` tesztet, mert `WHERE` nélkül minden jegyet átír.

### Módosítás és törlés (kiegészítés, az eddigi feladatokban nem kellett)

| Mit | Parancs (rootként) |
| :--- | :--- |
| Jog visszavonása | `REVOKE INSERT ON autokolcsonzo.kolcsonzesek FROM 'anna'@'%';` |
| Jelszó módosítása | `ALTER USER 'anna'@'%' IDENTIFIED BY 'ujjelszo';` |
| Szerepkör elvétele | `REVOKE statisztika FROM 'elemzo'@'%';` |
| Szerepkör törlése | `DROP ROLE IF EXISTS statisztika;` |

A `REVOKE`-ban ugyanazt add meg az `ON` után, mint a `GRANT`-ban. Az `autokolcsonzo.*` jogból egyetlen táblát így nem tudsz kivenni.

## 4. A három legutóbbi feladat

### Car-Rental (autókölcsönző)

```bash
cd "NEU/Osztaly13/AKK/DATABASE/26-1116-1122_Car-Rental/solti-csongor-autokolcsonzo"
docker run --name autokolcsonzo -e MYSQL_ROOT_PASSWORD=jelszo -v "$(pwd)/sql:/sql" -d mysql:latest
docker exec -it autokolcsonzo mysql -u root -p
```

```sql
CREATE DATABASE autokolcsonzo;  SHOW DATABASES;  USE autokolcsonzo;
SOURCE /sql/autok-table.sql;  SOURCE /sql/kolcsonzesek-table.sql;  SOURCE /sql/kolcsonzesek_nezet.sql;
SHOW TABLES;
SOURCE /sql/felhasznalok.sql;  SELECT user, host FROM mysql.user;
INSERT INTO autok (rendszam, marka, modell, ar_naponta) VALUES ('AA-BB-111','Toyota','Corolla',9500), ('GLX-132','Ford','Focus',4500);
SELECT * FROM autok;
```

- **16. feladat (anna):** belépés `docker exec -it autokolcsonzo mysql -u anna -p autokolcsonzo`, majd `INSERT INTO kolcsonzesek (auto_id, ugyfel, kolcsonzes_kezdete, kolcsonzes_vege) VALUES (11, 'Kiss Peter', '2024-12-11 12:35:00', NOW());`. Anna nem látja az `autok` táblát, ezért az id-t (11) a root `SELECT`-jéből írd be.
- **17. feladat (root):** `UPDATE kolcsonzesek SET kolcsonzes_kezdete = '2024-12-31 16:55:00' WHERE ugyfel = 'Kiss Peter';`, majd `SELECT * FROM kolcsonzesek;`.

### Telekommunikáció és Biztosítások

Mindkettőnél az egész mappát csatold fel `/feladat` néven, és futtasd a fájlokat:

```bash
cd "NEU/Osztaly13/AKK/DATABASE/26-1109-1115_Telekommunikacio"
docker run --name db -e MYSQL_ROOT_PASSWORD=jelszo -v "$(pwd):/feladat" -d mysql:latest
```

```sql
SOURCE /feladat/solticsongor-Telekommunikacio.sql;
SHOW TABLES;  DESCRIBE Mobiltelefon;
SOURCE /feladat/solticsongor-TelekommunikacioOneTable.sql;
```

- **Biztosítások:** mappa `26-1109-1115_Biztositasok`, fájlok `solticsongor-Biztositasok.sql` és `solticsongor-BiztositasokOneTable.sql`.
- Mindkét feladatban az első fájl a külön táblás megoldás, a `...OneTable.sql` az egytáblás.
- Minden fájl `DROP DATABASE IF EXISTS`-szel kezd, ezért bármikor újrafuttatható.

## 5. Gyakori hibák

| Hiba | Megoldás |
| :--- | :--- |
| `Conflict. The container name "/db" is already in use` | `docker rm -f db`, majd indítsd újra |
| `ERROR 2002 ... Can't connect` közvetlenül indítás után | Várj pár másodpercet, a MySQL még indul |
| `ERROR 1045 Access denied` | Rossz jelszó, a felhasználó még nincs létrehozva, vagy erről a hosztról nem léphet be |
| `ERROR 1044 Access denied ... to database` | Nincs joga az adatbázishoz. Ellenőrizd a `GRANT`-ot; szerepkörnél a `SET DEFAULT ROLE` is kell. |
| `ERROR 1142 ... command denied` | A felhasználónak nincs joga ehhez a táblához. Ez a jogok tesztelésénél jó jel. |
| `ERROR 1143 ... command denied ... for column` | Nincs joga az oszlophoz, például `UPDATE ... WHERE` esetén hiányzik a `SELECT` jog |
| `ERROR 1396 Operation CREATE USER failed` | A felhasználó már létezik: előtte `DROP USER IF EXISTS 'anna'@'%';` |
| `ERROR 1410 You are not allowed to create a user with GRANT` | Nincs ilyen felhasználó ezzel a hoszttal: előbb `CREATE USER`, és ellenőrizd a nevet és a hosztot |
| `ERROR 1146 Table ... doesn't exist` a `GRANT`-nál | Előbb hozd létre a táblát vagy a nézetet, utána add meg a jogot |
| `ERROR 1046 No database selected` | `USE adatbazis;` |
| `SOURCE` nem fut, `ERROR 1064 near 'SOURCE'` | Csak interaktív módban (`docker exec -it`) működik. Csővel (`\|`) futtatva add hozzá: `--commands=ON`. |
| `Failed to open file` a `SOURCE`-nál | Rossz útvonal: a konténeren belüli mount nevet használd (`/sql/...`, `/feladat/...`) |
| Eltűnnek vagy elcsúsznak az ékezetek beírásnál | Írj ékezet nélkül, vagy lépj be így: `docker exec -it -e LANG=C.UTF-8 db mysql -u root -p` |

## 6. Takarítás

```bash
docker rm -f db
```
