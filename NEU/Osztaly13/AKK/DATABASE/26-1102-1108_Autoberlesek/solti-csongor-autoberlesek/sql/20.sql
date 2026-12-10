-- A mysql kliensben nem lehet mas felhasznalora atjelentkezni (a 'connect' parancs
-- csak adatbazist es hostot valt). Ki kell lepni (exit), majd adminkent belepni:
-- docker exec -it berles mysql -u admin -p autoberlesek
-- (jelszo: admin)

-- Ellenorzes, hogy valoban admin van bejelentkezve:
SELECT USER(), CURRENT_USER();

-- Ezutan a 21-22. feladat lekerdezeseit admin neven futtatjuk (21.sql, 22.sql).
