-- 1. Relaciok (az EK-diagram atalakitasa):
--   film(azonosito [PK], cim, hossz, hang, felirat, ev, korhatar)
--   terem(nev [PK], ferohely)
--   vetites(terem_nev [PK, FK -> terem], vetites_kezdete [PK], film_azonosito [FK -> film])
--   A Vetites N:M kapcsolat kulon tablaba kerul. Egy teremben egy idopontban egy vetites lehet,
--   ezert a terem es a kezdes ideje egyutt az elsodleges kulcs.

-- 2.
-- !Adatbázis
DROP DATABASE IF EXISTS `mozi`;

CREATE DATABASE `mozi` CHARACTER SET utf8 COLLATE utf8_hungarian_ci;

USE `mozi`;

-- ?Táblák:
CREATE TABLE `film` (
    `azonosito` INT NOT NULL PRIMARY KEY AUTO_INCREMENT,
    `cim` VARCHAR(100) NOT NULL,
    `hossz` SMALLINT NOT NULL,
    `hang` VARCHAR(20) NOT NULL,
    `felirat` VARCHAR(20),
    `ev` SMALLINT NOT NULL,
    `korhatar` TINYINT NOT NULL
);

CREATE TABLE `terem` (
    `nev` VARCHAR(20) NOT NULL PRIMARY KEY,
    `ferohely` SMALLINT NOT NULL
);

-- *Kapcsolatok:
CREATE TABLE `vetites` (
    `terem_nev` VARCHAR(20) NOT NULL,
    `vetites_kezdete` DATETIME NOT NULL,
    `film_azonosito` INT NOT NULL,
    PRIMARY KEY (`terem_nev`, `vetites_kezdete`),
    FOREIGN KEY (`film_azonosito`) REFERENCES `film`(`azonosito`) ON DELETE RESTRICT ON UPDATE CASCADE,
    FOREIGN KEY (`terem_nev`) REFERENCES `terem`(`nev`) ON DELETE RESTRICT ON UPDATE CASCADE
);
