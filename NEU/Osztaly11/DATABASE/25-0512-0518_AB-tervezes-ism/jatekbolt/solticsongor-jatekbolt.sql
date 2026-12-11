-- 2. feladat - Relacios sema:
--   gyarto(gyarto_id [PK], nev, weboldal, email, telefonszam)
--   jatek(cikkszam [PK], cim, ar, minimum_kor, maximum_kor, jatekos_min, jatekos_max, nyelv, keszlet, gyarto_id [FK -> gyarto])
--   kategoria(kategoria_id [PK], nev)
--   jatek_kategoria(jatek_cikkszam [PK, FK -> jatek], kategoria_id [PK, FK -> kategoria])
--   (az email, telefonszam es keszlet oszlopok a 3d) es 3e) feladatban kerulnek be ALTER TABLE-lel)

-- 3. feladat
-- a)
DROP DATABASE IF EXISTS `jatekbolt`;

CREATE DATABASE `jatekbolt` CHARACTER SET utf8 COLLATE utf8_hungarian_ci;

USE `jatekbolt`;

-- b)
CREATE TABLE `gyarto` (
    `gyarto_id` INT AUTO_INCREMENT PRIMARY KEY,
    `nev` VARCHAR(100) NOT NULL UNIQUE,
    `weboldal` VARCHAR(255)
);

CREATE TABLE `jatek` (
    `cikkszam` VARCHAR(20) PRIMARY KEY,
    `cim` VARCHAR(100) NOT NULL,
    `ar` INT NOT NULL,
    `minimum_kor` TINYINT NOT NULL,
    `maximum_kor` TINYINT DEFAULT NULL,
    `jatekos_min` TINYINT NOT NULL,
    `jatekos_max` TINYINT NOT NULL,
    `nyelv` VARCHAR(30) NOT NULL,
    `gyarto_id` INT NOT NULL,
    FOREIGN KEY (`gyarto_id`) REFERENCES `gyarto`(`gyarto_id`) ON DELETE RESTRICT ON UPDATE CASCADE
);

CREATE TABLE `kategoria` (
    `kategoria_id` INT AUTO_INCREMENT PRIMARY KEY,
    `nev` VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE `jatek_kategoria` (
    `jatek_cikkszam` VARCHAR(20) NOT NULL,
    `kategoria_id` INT NOT NULL,
    PRIMARY KEY (`jatek_cikkszam`, `kategoria_id`),
    FOREIGN KEY (`jatek_cikkszam`) REFERENCES `jatek`(`cikkszam`) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (`kategoria_id`) REFERENCES `kategoria`(`kategoria_id`) ON DELETE CASCADE ON UPDATE CASCADE
);

-- c)
-- A jatekok.csv adatai; a '-' (nincs felso korhatar) NULL lett, a GDR44 ismetlodo kategoriaja egyszer szerepel.
INSERT INTO `gyarto` (`nev`, `weboldal`) VALUES
('The Op', 'https://theop.games'),
('Mattel Inc.', 'https://mattel.com'),
('Gamewright', 'https://gamewright.com'),
('Winning Moves Games', 'https://www.winning-moves.com');

INSERT INTO `kategoria` (`nev`) VALUES
('deck-buildig'),
('kooperatív'),
('kártyajáték'),
('kompetitív'),
('kiegészítő'),
('táblajáték'),
('puzzle');

INSERT INTO `jatek` (`cikkszam`, `cim`, `ar`, `minimum_kor`, `maximum_kor`, `jatekos_min`, `jatekos_max`, `nyelv`, `gyarto_id`) VALUES
('HPHOGW', 'Harry Potter Hogwarts Battle Monster box angol nyelvű kiegészítő', 10490, 11, NULL, 2, 4, 'magyar', (SELECT `gyarto_id` FROM `gyarto` WHERE `nev` = 'The Op')),
('DB105', 'Harry Potter: Roxforti csata társasjáték', 19990, 11, NULL, 2, 4, 'magyar', (SELECT `gyarto_id` FROM `gyarto` WHERE `nev` = 'The Op')),
('GDR44', 'Uno Flip kártyajáték', 2790, 7, NULL, 2, 10, 'magyar', (SELECT `gyarto_id` FROM `gyarto` WHERE `nev` = 'Mattel Inc.')),
('GWDES', 'A Tiltott Sivatag társasjáték', 8490, 10, NULL, 2, 5, 'magyar', (SELECT `gyarto_id` FROM `gyarto` WHERE `nev` = 'Gamewright')),
('WM00396-ML1-6', 'Rick and Morty 1000 db puzzle', 5490, 3, 100, 1, 6, 'francia', (SELECT `gyarto_id` FROM `gyarto` WHERE `nev` = 'Winning Moves Games'));

INSERT INTO `jatek_kategoria` (`jatek_cikkszam`, `kategoria_id`) VALUES
('HPHOGW', (SELECT `kategoria_id` FROM `kategoria` WHERE `nev` = 'deck-buildig')),
('HPHOGW', (SELECT `kategoria_id` FROM `kategoria` WHERE `nev` = 'kooperatív')),
('HPHOGW', (SELECT `kategoria_id` FROM `kategoria` WHERE `nev` = 'kártyajáték')),
('DB105', (SELECT `kategoria_id` FROM `kategoria` WHERE `nev` = 'deck-buildig')),
('DB105', (SELECT `kategoria_id` FROM `kategoria` WHERE `nev` = 'kooperatív')),
('DB105', (SELECT `kategoria_id` FROM `kategoria` WHERE `nev` = 'kártyajáték')),
('DB105', (SELECT `kategoria_id` FROM `kategoria` WHERE `nev` = 'kiegészítő')),
('GDR44', (SELECT `kategoria_id` FROM `kategoria` WHERE `nev` = 'kártyajáték')),
('GDR44', (SELECT `kategoria_id` FROM `kategoria` WHERE `nev` = 'kompetitív')),
('GWDES', (SELECT `kategoria_id` FROM `kategoria` WHERE `nev` = 'kooperatív')),
('GWDES', (SELECT `kategoria_id` FROM `kategoria` WHERE `nev` = 'táblajáték')),
('WM00396-ML1-6', (SELECT `kategoria_id` FROM `kategoria` WHERE `nev` = 'puzzle'));

-- d)
ALTER TABLE `jatek`
ADD `keszlet` INT NOT NULL DEFAULT 0;

-- e)
ALTER TABLE `gyarto`
ADD `email` VARCHAR(100) DEFAULT NULL,
ADD `telefonszam` VARCHAR(20) DEFAULT NULL;

-- f)
UPDATE `jatek`
SET `nyelv` = 'magyar'
WHERE `cim` = 'Rick and Morty 1000 db puzzle';

-- g)
SELECT j.`cikkszam`, j.`cim`
FROM `jatek` j
INNER JOIN `jatek_kategoria` jk ON jk.`jatek_cikkszam` = j.`cikkszam`
INNER JOIN `kategoria` k ON k.`kategoria_id` = jk.`kategoria_id`
WHERE k.`nev` = 'kooperatív'
  AND 4 BETWEEN j.`jatekos_min` AND j.`jatekos_max`;

-- h)
SELECT `cikkszam`, `cim`
FROM `jatek`
WHERE `minimum_kor` <= 8
  AND (`maximum_kor` IS NULL OR `maximum_kor` >= 8);

-- i)
SELECT j.*, gy.`nev` AS `gyarto_nev`, gy.`weboldal`, gy.`email`, gy.`telefonszam`
FROM `jatek` j
INNER JOIN `gyarto` gy ON gy.`gyarto_id` = j.`gyarto_id`;

-- j)
SELECT gy.`nev` AS `gyarto`, COUNT(j.`cikkszam`) AS `jatekok_szama`
FROM `gyarto` gy
LEFT JOIN `jatek` j ON j.`gyarto_id` = gy.`gyarto_id`
GROUP BY gy.`gyarto_id`, gy.`nev`;
