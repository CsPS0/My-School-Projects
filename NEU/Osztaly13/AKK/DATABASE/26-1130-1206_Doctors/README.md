# Orvosok

DATABASE feladat, 2026. 11.30. – 12.06.

Feladatleírás: `doctors.pdf`, képernyőképek: `solti-csongor-orvosok/solti-csongor-orvosok.docx`

## Indítás

```bash
cd "NEU/Osztaly13/AKK/DATABASE/26-1130-1206_Doctors/solti-csongor-orvosok"
docker run --name orvosok -e MYSQL_ROOT_PASSWORD=jelszo -v "$(pwd)/sql:/sql" -d mysql:9.7.1
docker exec -it -e LANG=C.UTF-8 orvosok mysql -u root -p
```

A `mysql>` promptban (jelszó: `jelszo`):

```sql
SOURCE /sql/4.sql;
SOURCE /sql/5.sql;
SOURCE /sql/6.sql;
SOURCE /sql/7.sql;
SOURCE /sql/8.sql;
SOURCE /sql/9.sql;
SOURCE /sql/10.sql;
SOURCE /sql/12.sql;
```

A `12.sql` a `felhasznalok.sql` fájlt (11. feladat) futtatja. A többi fájlhoz `exit` után más felhasználóként kell belépni (a jelszó a név), például:

```bash
docker exec -it -e LANG=C.UTF-8 orvosok mysql -u kalman -p orvosok
```

| Fájl | Felhasználó |
|---|---|
| `13.sql` | `kalman` (admin) |
| `14.sql`, `15.sql` | `akos` (recepciós), a `15.sql` helyesen `ERROR 1142` hibát ad |
| `16.sql` | `kalman` (admin) |

Takarítás: `docker rm -f orvosok`
