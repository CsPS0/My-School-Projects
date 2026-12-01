SET NAMES utf8mb4;

CREATE DATABASE IF NOT EXISTS `horgaszat`;

USE `horgaszat`;

CREATE TABLE `horgaszok` (
    `horgaszID` INT AUTO_INCREMENT PRIMARY KEY,
    `nev` VARCHAR(20) NOT NULL,
    `szuletesiDatum` DATETIME NOT NULL
);

INSERT INTO `horgaszok` (`nev`, `szuletesiDatum`)
VALUES
    ('Alma Alfréd', '1964-02-29'),
    ('Bagosi Bence', '2005-08-27'),
    ('Cinege Cecília', '2010-10-10'),
    ('Duranda Dénes', '2016-04-12');

CREATE TABLE `teruletek` (
    `teruletID` INT AUTO_INCREMENT PRIMARY KEY,
    `nev` VARCHAR(50) NOT NULL,
    `kiemelten_vedett` BOOLEAN NOT NULL
);

INSERT INTO `teruletek` (`nev`, `kiemelten_vedett`)
VALUES
    ('Tó', FALSE),
    ('Védett tó', TRUE);

CREATE TABLE `engedelyek` (
    `engedelyID` INT AUTO_INCREMENT PRIMARY KEY,
    `horgaszID` INT NOT NULL,
    `teruletID` INT NOT NULL,
    `kiseroID` INT,
    `tipus` VARCHAR(20) NOT NULL,
    `kezdet` DATE NOT NULL,
    `veg` DATE NOT NULL,
    FOREIGN KEY (`horgaszID`) REFERENCES `horgaszok`(`horgaszID`),
    FOREIGN KEY (`teruletID`) REFERENCES `teruletek`(`teruletID`),
    FOREIGN KEY (`kiseroID`) REFERENCES `horgaszok`(`horgaszID`)
);

INSERT INTO `engedelyek` (`horgaszID`, `teruletID`, `tipus`, `kezdet`, `veg`)
VALUES
    (1, 1, 'napi', '2026-06-14', '2026-06-14'),
    (2, 1, 'idoszakos', '2026-06-14', '2026-06-20'),
    (3, 1, 'éves', '2026-06-14', '2026-12-31');

CREATE TABLE `szabalyok` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `horgaszID` INT NOT NULL UNIQUE,
    `aktiv` BOOLEAN NOT NULL,
    `eltiltas_kezd` DATE,
    `eltiltas_bef` DATE,
    FOREIGN KEY (`horgaszID`) REFERENCES `horgaszok`(`horgaszID`),
    CHECK ((`eltiltas_kezd` IS NULL) = (`eltiltas_bef` IS NULL))
);

INSERT INTO `szabalyok` (`horgaszID`, `aktiv`)
VALUES
    (1, TRUE),
    (2, TRUE),
    (3, TRUE),
    (4, TRUE);

CREATE TABLE `tagsag` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `horgaszID` INT NOT NULL,
    `ev` INT NOT NULL,
    FOREIGN KEY (`horgaszID`) REFERENCES `horgaszok`(`horgaszID`)
);

INSERT INTO `tagsag` (`horgaszID`, `ev`)
VALUES
    (2, 2026),
    (3, 2026);
