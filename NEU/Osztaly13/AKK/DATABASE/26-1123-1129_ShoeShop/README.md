# ShoeShop

DATABASE feladat, 2026. 11.23. – 11.29.

Feladatleírás és források: `shoe-shop.pdf`, `shoe-shop.sql`

## Indítás

```bash
cd "NEU/Osztaly13/AKK/DATABASE/26-1123-1129_ShoeShop"
docker run --name shoe_shop -e MYSQL_ROOT_PASSWORD=jelszo -v "$(pwd):/feladat" -d mysql:latest
docker exec -it shoe_shop mysql -u root -p
```

A `mysql>` promptban (jelszó: `jelszo`):

```sql
SOURCE /feladat/megoldas-ures.sql;
```

A `megoldas-ures.sql` az összes feladatot tartalmazza, a `sql` mappában feladatonként külön fájl van (`1.sql` … `19.sql`). A 2. feladat a `shoe-shop.sql` futtatása, ez újra létrehozza a `shoe_shop` adatbázist a táblákkal és adatokkal.

Takarítás: `docker rm -f shoe_shop`
