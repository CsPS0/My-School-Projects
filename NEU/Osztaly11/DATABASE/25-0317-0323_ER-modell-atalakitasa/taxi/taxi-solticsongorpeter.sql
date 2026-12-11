-- 1. Relaciok (az EK-diagram atalakitasa):
--   sofor(engedely [PK], nev)
--   sofor_telefon(engedely [PK, FK -> sofor], telefonszam [PK])
--   taxi(rendszam [PK], tipus, ferohely, sofor_engedely [FK -> sofor, egyedi])
--   fuvar(indulasi_ido [PK], indulasi_cim [PK], utas_nev, cel, km, rendszam [FK -> taxi])
--   - A Telefon tobberteku tulajdonsag, ezert kulon tablaba kerul.
--   - A Vezeti 1:1 kapcsolat: a taxi tablaban a sofor_engedely egyedi idegen kulcs.
--   - A TaxiFuvar 1:N kapcsolat: a fuvar tabla hivatkozik a taxi rendszamara.
--   - Az Indulas osszetett kulcs-tulajdonsag, a reszei (ido, cim) kulon oszlopok, egyutt elsodleges kulcs.

-- 2.
-- !Adatbázis
DROP DATABASE IF EXISTS `taxi`;

CREATE DATABASE `taxi` CHARACTER SET utf8 COLLATE utf8_hungarian_ci;

USE `taxi`;

-- ?Táblák:
CREATE TABLE `sofor` (
    `engedely` VARCHAR(20) NOT NULL PRIMARY KEY,
    `nev` VARCHAR(50) NOT NULL
);

CREATE TABLE `sofor_telefon` (
    `engedely` VARCHAR(20) NOT NULL,
    `telefonszam` VARCHAR(20) NOT NULL,
    PRIMARY KEY (`engedely`, `telefonszam`),
    FOREIGN KEY (`engedely`) REFERENCES `sofor`(`engedely`) ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE TABLE `taxi` (
    `rendszam` VARCHAR(10) NOT NULL PRIMARY KEY,
    `tipus` VARCHAR(30) NOT NULL,
    `ferohely` TINYINT NOT NULL,
    `sofor_engedely` VARCHAR(20) NOT NULL UNIQUE,
    FOREIGN KEY (`sofor_engedely`) REFERENCES `sofor`(`engedely`) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- *Kapcsolatok:
CREATE TABLE `fuvar` (
    `indulasi_ido` DATETIME NOT NULL,
    `indulasi_cim` VARCHAR(100) NOT NULL,
    `utas_nev` VARCHAR(50) NOT NULL,
    `cel` VARCHAR(100) NOT NULL,
    `km` DECIMAL(6,1) NOT NULL,
    `rendszam` VARCHAR(10) NOT NULL,
    PRIMARY KEY (`indulasi_ido`, `indulasi_cim`),
    FOREIGN KEY (`rendszam`) REFERENCES `taxi`(`rendszam`) ON DELETE RESTRICT ON UPDATE CASCADE
);
