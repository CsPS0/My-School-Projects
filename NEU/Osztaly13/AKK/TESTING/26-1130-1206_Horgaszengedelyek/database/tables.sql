CREATE DATABASE IF NOT EXISTS `horgaszat`;   

CREATE TABLE `engedelyek` (
    `engedelyID` INT AUTO_INCREMENT PRIMARY KEY,
    `tipus` VARCHAR(20),
    `kezdet` DATE NOT NULL,
    `veg` DATE NOT NULL
);

INSERT INTO `engedelyek` (`tipus`, `kezdet`, `veg`)
VALUES
    ('napi', 2024-06-14, 2024-08-14),
    ('idoszakos', 2024-06-14, 2024-06-21),
    ('éves', 2024-06-14m 2024-12-31);

CREATE TABLE `horgaszok` (
    `horgaszID` INT AUTO_INCREMENT PRIMARY KEY,
    `nev` VARCHAR(20) NOT NULL,
    `nem` VARCHAR(10) NOT NULL,
    `szuletesiDatum` DATETIME NOT NULL,
    `email` VARCHAR(50) NOT NULL,
    `telefonszam` VARCHAR(20) NOT NULL,
)

INSERT INTO `horgaszok` (`nev`, `nem`, `szuletesiDatum`, `email`, `telefonszam`)
VALUES
    ('Alma Alfréd', 'férfi', 1964-02-29, 'alma.alfred@afraid.com', '+36301112233')
    ('Bagosi Bence', 'férfi', 2005-08-27, 'furnovsky963@furnovsky.hu', '+36705315337')
    ('Cinege Cecília', 'nő', 2010-10-10, 'cinege.cecilia@cinege.hu', '+363011112233')
    ('Duranda Dénes', 'férfi', 2026-04-12, 'dunapart@tisza.hu', '+363012121212')

CREATE TABLE `szabalyok` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `aktiv` BOOLEAN NOT NULL,
    `statusz` VARCHAR(20) NOT NULL,
    `eltiltas_kezd` DATE NOT NULL,
    `eltiltas_bef` DATE NOT NULL,
    --A rendszer nem engedélyezhet olyan kérelmet, amelynek kezdő dátuma későbbi a befejező dátumánál.
)

CREATE TABLE `tagsag` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `aktiv`
    CONSTRAINT `aktiv`
    FOREIGN KEY (`aktiv`) REFERENCES `szabalyok`(`aktiv`)
);
