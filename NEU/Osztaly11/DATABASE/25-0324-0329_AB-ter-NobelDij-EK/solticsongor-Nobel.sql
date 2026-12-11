-- Europai Nobel-dijasok - adatbazis terv es import (az EK-diagram kep nem resze ennek a fajlnak)
--
-- Relacios sema (3NF):
--   kategoriak(kategoria_id [PK], kategoria_nev)
--   kontinensek(kontinens_id [PK], kontinens_nev)
--   dijazottak(dijazott_azon [PK], nev, jelleg)
--   szemelyek(dijazott_azon [PK, FK -> dijazottak], teljes_nev, nem, szuletesi_ev, szuletesi_datum, kontinens_id [FK -> kontinensek])
--   szervezetek(dijazott_azon [PK, FK -> dijazottak], rovidites, alapitas_eve)
--   dijak(ev [PK], kategoria_id [PK, FK -> kategoriak], dijazott_azon [PK, FK -> dijazottak], indoklas)
--   intezmenyek(intezmeny_id [PK], intezmeny_nev)
--   hovatartozasok(ev [PK, FK], kategoria_id [PK, FK], dijazott_azon [PK, FK] -> dijak, intezmeny_id [PK, FK -> intezmenyek])
--
-- Megjegyzesek:
--   - A szemely_nev es a szervezet_nev mindig megegyezik a nev oszloppal, ezert csak a nev marad meg.
--   - A hovatartozas dijankent valtozhat (pl. ugyanaz a dijazott mas intezmenyhez tartozott a 2. dijnal),
--     ezert a hovatartozasok tabla a dijak tablahoz kapcsolodik, es tetszoleges szamu intezmeny megadhato.
--   - szuletesi_ev csak akkor van kitoltve, ha a pontos szuletesi datum nem ismert.

DROP DATABASE IF EXISTS `Nobel`;
CREATE DATABASE `Nobel`
CHARACTER SET utf8mb4
COLLATE utf8mb4_hungarian_ci;

USE `Nobel`;

CREATE TABLE `kategoriak` (
    `kategoria_id` TINYINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    `kategoria_nev` VARCHAR(20) NOT NULL UNIQUE
);

CREATE TABLE `kontinensek` (
    `kontinens_id` TINYINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    `kontinens_nev` VARCHAR(20) NOT NULL UNIQUE
);

CREATE TABLE `dijazottak` (
    `dijazott_azon` INT NOT NULL PRIMARY KEY,
    `nev` VARCHAR(100) NOT NULL,
    `jelleg` ENUM('Személy', 'Szervezet') NOT NULL
);

CREATE TABLE `szemelyek` (
    `dijazott_azon` INT NOT NULL PRIMARY KEY,
    `teljes_nev` VARCHAR(100) NOT NULL,
    `nem` ENUM('férfi', 'nő'),
    `szuletesi_ev` SMALLINT,
    `szuletesi_datum` DATE,
    `kontinens_id` TINYINT,
    FOREIGN KEY (`dijazott_azon`) REFERENCES `dijazottak` (`dijazott_azon`) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (`kontinens_id`) REFERENCES `kontinensek` (`kontinens_id`) ON DELETE SET NULL ON UPDATE CASCADE
);

CREATE TABLE `szervezetek` (
    `dijazott_azon` INT NOT NULL PRIMARY KEY,
    `rovidites` VARCHAR(20),
    `alapitas_eve` SMALLINT,
    FOREIGN KEY (`dijazott_azon`) REFERENCES `dijazottak` (`dijazott_azon`) ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE TABLE `dijak` (
    `ev` SMALLINT NOT NULL,
    `kategoria_id` TINYINT NOT NULL,
    `dijazott_azon` INT NOT NULL,
    `indoklas` VARCHAR(500) NOT NULL,
    PRIMARY KEY (`ev`, `kategoria_id`, `dijazott_azon`),
    FOREIGN KEY (`kategoria_id`) REFERENCES `kategoriak` (`kategoria_id`) ON DELETE RESTRICT ON UPDATE CASCADE,
    FOREIGN KEY (`dijazott_azon`) REFERENCES `dijazottak` (`dijazott_azon`) ON DELETE RESTRICT ON UPDATE CASCADE
);

CREATE TABLE `intezmenyek` (
    `intezmeny_id` INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    `intezmeny_nev` VARCHAR(200) NOT NULL UNIQUE
);

CREATE TABLE `hovatartozasok` (
    `ev` SMALLINT NOT NULL,
    `kategoria_id` TINYINT NOT NULL,
    `dijazott_azon` INT NOT NULL,
    `intezmeny_id` INT NOT NULL,
    PRIMARY KEY (`ev`, `kategoria_id`, `dijazott_azon`, `intezmeny_id`),
    FOREIGN KEY (`ev`, `kategoria_id`, `dijazott_azon`) REFERENCES `dijak` (`ev`, `kategoria_id`, `dijazott_azon`) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (`intezmeny_id`) REFERENCES `intezmenyek` (`intezmeny_id`) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- Import
-- A nobel_adat.xlsx-bol keszult a nobel_adat.csv (UTF-8, tabulatorral tagolt, elso sor fejlec).
-- Futtatas: a mysql klienst ebbol a mappabol inditsd: mysql --local-infile=1 -u root -p < solticsongor-Nobel.sql
-- A szerveren is engedelyezni kell: SET GLOBAL local_infile = 1;
-- Az adatok elobb egy ideiglenes tablaba kerulnek, onnan INSERT ... SELECT tolti a vegleges tablakat.

CREATE TABLE `nobel_import` (
    `ev` SMALLINT,
    `kategoria` VARCHAR(20),
    `indoklas` VARCHAR(500),
    `dijazott_azon` INT,
    `nev` VARCHAR(100),
    `szemely_teljes_nev` VARCHAR(100),
    `nem` VARCHAR(10),
    `szuletesi_ev` SMALLINT,
    `szuletesi_datum` DATE,
    `szuletesi_hely` VARCHAR(20),
    `rovidites` VARCHAR(20),
    `alapitas_eve` SMALLINT,
    `jelleg` VARCHAR(10),
    `hovatartozas_1` VARCHAR(200),
    `hovatartozas_2` VARCHAR(200),
    `hovatartozas_3` VARCHAR(200),
    `hovatartozas_4` VARCHAR(200)
);

LOAD DATA LOCAL INFILE 'nobel_adat.csv'
INTO TABLE `nobel_import`
CHARACTER SET utf8mb4
FIELDS TERMINATED BY '\t'
LINES TERMINATED BY '\n'
IGNORE 1 LINES
(@ev, @kategoria, @indoklas, @azon, @nev, @szemely_nev, @teljes_nev, @nem, @szev, @szdatum, @szhely,
 @szervezet_nev, @rovidites, @alapitas, @jelleg, @h1, @h2, @h3, @h4)
SET `ev` = @ev,
    `kategoria` = @kategoria,
    `indoklas` = @indoklas,
    `dijazott_azon` = @azon,
    `nev` = @nev,
    `szemely_teljes_nev` = NULLIF(@teljes_nev, ''),
    `nem` = NULLIF(@nem, ''),
    `szuletesi_ev` = NULLIF(@szev, ''),
    `szuletesi_datum` = NULLIF(@szdatum, ''),
    `szuletesi_hely` = NULLIF(@szhely, ''),
    `rovidites` = NULLIF(@rovidites, ''),
    `alapitas_eve` = NULLIF(@alapitas, ''),
    `jelleg` = @jelleg,
    `hovatartozas_1` = NULLIF(@h1, ''),
    `hovatartozas_2` = NULLIF(@h2, ''),
    `hovatartozas_3` = NULLIF(@h3, ''),
    `hovatartozas_4` = NULLIF(TRIM(TRAILING '\r' FROM @h4), '');

INSERT INTO `kategoriak` (`kategoria_nev`)
SELECT DISTINCT `kategoria` FROM `nobel_import` ORDER BY `kategoria`;

INSERT INTO `kontinensek` (`kontinens_nev`)
SELECT DISTINCT `szuletesi_hely` FROM `nobel_import` WHERE `szuletesi_hely` IS NOT NULL ORDER BY `szuletesi_hely`;

INSERT INTO `dijazottak` (`dijazott_azon`, `nev`, `jelleg`)
SELECT DISTINCT `dijazott_azon`, `nev`, `jelleg` FROM `nobel_import`;

INSERT INTO `szemelyek` (`dijazott_azon`, `teljes_nev`, `nem`, `szuletesi_ev`, `szuletesi_datum`, `kontinens_id`)
SELECT DISTINCT i.`dijazott_azon`, i.`szemely_teljes_nev`, i.`nem`, i.`szuletesi_ev`, i.`szuletesi_datum`, k.`kontinens_id`
FROM `nobel_import` i
LEFT JOIN `kontinensek` k ON k.`kontinens_nev` = i.`szuletesi_hely`
WHERE i.`jelleg` = 'Személy';

INSERT INTO `szervezetek` (`dijazott_azon`, `rovidites`, `alapitas_eve`)
SELECT DISTINCT `dijazott_azon`, `rovidites`, `alapitas_eve`
FROM `nobel_import`
WHERE `jelleg` = 'Szervezet';

INSERT INTO `dijak` (`ev`, `kategoria_id`, `dijazott_azon`, `indoklas`)
SELECT i.`ev`, k.`kategoria_id`, i.`dijazott_azon`, i.`indoklas`
FROM `nobel_import` i
INNER JOIN `kategoriak` k ON k.`kategoria_nev` = i.`kategoria`;

INSERT INTO `intezmenyek` (`intezmeny_nev`)
SELECT `hovatartozas_1` FROM `nobel_import` WHERE `hovatartozas_1` IS NOT NULL
UNION
SELECT `hovatartozas_2` FROM `nobel_import` WHERE `hovatartozas_2` IS NOT NULL
UNION
SELECT `hovatartozas_3` FROM `nobel_import` WHERE `hovatartozas_3` IS NOT NULL
UNION
SELECT `hovatartozas_4` FROM `nobel_import` WHERE `hovatartozas_4` IS NOT NULL;

INSERT INTO `hovatartozasok` (`ev`, `kategoria_id`, `dijazott_azon`, `intezmeny_id`)
SELECT i.`ev`, k.`kategoria_id`, i.`dijazott_azon`, t.`intezmeny_id`
FROM `nobel_import` i
INNER JOIN `kategoriak` k ON k.`kategoria_nev` = i.`kategoria`
INNER JOIN `intezmenyek` t ON t.`intezmeny_nev` = i.`hovatartozas_1`
UNION
SELECT i.`ev`, k.`kategoria_id`, i.`dijazott_azon`, t.`intezmeny_id`
FROM `nobel_import` i
INNER JOIN `kategoriak` k ON k.`kategoria_nev` = i.`kategoria`
INNER JOIN `intezmenyek` t ON t.`intezmeny_nev` = i.`hovatartozas_2`
UNION
SELECT i.`ev`, k.`kategoria_id`, i.`dijazott_azon`, t.`intezmeny_id`
FROM `nobel_import` i
INNER JOIN `kategoriak` k ON k.`kategoria_nev` = i.`kategoria`
INNER JOIN `intezmenyek` t ON t.`intezmeny_nev` = i.`hovatartozas_3`
UNION
SELECT i.`ev`, k.`kategoria_id`, i.`dijazott_azon`, t.`intezmeny_id`
FROM `nobel_import` i
INNER JOIN `kategoriak` k ON k.`kategoria_nev` = i.`kategoria`
INNER JOIN `intezmenyek` t ON t.`intezmeny_nev` = i.`hovatartozas_4`;

DROP TABLE `nobel_import`;
