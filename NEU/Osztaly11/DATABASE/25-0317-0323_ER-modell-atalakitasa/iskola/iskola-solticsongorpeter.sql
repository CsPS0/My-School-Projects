-- 1. Relaciok (az EK-diagram atalakitasa):
--   tanar(id [PK], Nev, E-mail)
--   vegzettseg(tanar_id [PK, FK -> tanar], Vegzettseg [PK])   -- tobberteku tulajdonsag
--   tantargy(id [PK], nev, evfolyam, tanterv)
--   diak(taj [PK], osztaly, szulido, nev)                     -- a Kor szarmaztatott, nem taroljuk
--   tanitja(tanar_id [PK, FK -> tanar], tantargy_id [PK, FK -> tantargy])
--   tanulja(diak_id [PK, FK -> diak], targy_id [PK, FK -> tantargy], tanev [PK])

-- 2.
-- !Adatbázis
DROP DATABASE IF EXISTS `iskola`;

CREATE DATABASE `iskola` CHARACTER SET utf8 COLLATE utf8_hungarian_ci;

USE `iskola`;

-- ?Táblák:
CREATE TABLE `tanar` (
    `id` INT NOT NULL PRIMARY KEY AUTO_INCREMENT,
    `Nev` VARCHAR(50) NOT NULL,
    `E-mail` VARCHAR(50) NOT NULL
);

CREATE TABLE `vegzettseg` (
    `Vegzettseg` VARCHAR(50) NOT NULL,
    `tanar_id` INT NOT NULL,
    PRIMARY KEY (`tanar_id`, `Vegzettseg`),
    FOREIGN KEY (`tanar_id`) REFERENCES `tanar`(`id`) ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE TABLE `tantargy` (
    `id` INT NOT NULL PRIMARY KEY AUTO_INCREMENT,
    `nev` VARCHAR(30) NOT NULL,
    `evfolyam` TINYINT NOT NULL,
    `tanterv` VARCHAR(60) NOT NULL
);

CREATE TABLE `diak` (
    `taj` CHAR(9) NOT NULL PRIMARY KEY,
    `osztaly` VARCHAR(4) NOT NULL,
    `szulido` DATE NOT NULL,
    `nev` VARCHAR(50) NOT NULL
);

-- *Kapcsolatok:
CREATE TABLE `tanitja` (
    `tanar_id` INT NOT NULL,
    `tantargy_id` INT NOT NULL,
    PRIMARY KEY (`tanar_id`, `tantargy_id`),
    FOREIGN KEY (`tanar_id`) REFERENCES `tanar`(`id`) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (`tantargy_id`) REFERENCES `tantargy`(`id`) ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE TABLE `tanulja` (
    `targy_id` INT NOT NULL,
    `diak_id` CHAR(9) NOT NULL,
    `tanev` VARCHAR(10) NOT NULL,
    PRIMARY KEY (`diak_id`, `targy_id`, `tanev`),
    FOREIGN KEY (`targy_id`) REFERENCES `tantargy`(`id`) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (`diak_id`) REFERENCES `diak`(`taj`) ON DELETE CASCADE ON UPDATE CASCADE
);
