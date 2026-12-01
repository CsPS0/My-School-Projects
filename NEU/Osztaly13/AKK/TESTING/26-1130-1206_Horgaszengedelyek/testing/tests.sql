SET NAMES utf8mb4;

CREATE TEMPORARY TABLE `tesztek` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `teszt` VARCHAR(100) NOT NULL,
    `elvart` BOOLEAN NOT NULL,
    `kapott` BOOLEAN
);

START TRANSACTION;

DELETE FROM `engedelyek`;

INSERT INTO `horgaszok` (`horgaszID`, `nev`, `szuletesiDatum`)
VALUES
    (101, 'Felnőtt', '1964-02-29'),
    (102, 'Gyermek', '2014-06-10'),
    (103, 'Kísérő', '2008-06-01'),
    (104, 'Gyermek 2', '2015-01-01'),
    (105, 'Gyermek 3', '2016-01-01'),
    (106, 'Inaktív', '1980-01-01'),
    (107, 'Eltiltott', '1980-01-01'),
    (108, 'Fiatal kísérő', '2008-06-02'),
    (109, 'Nem fizetett', '1980-01-01'),
    (110, 'Csak 2027', '1980-01-01'),
    (111, '2026 és 2027', '1980-01-01'),
    (112, 'Inaktív kísérő', '1980-01-01'),
    (113, 'Eltiltott kísérő', '1980-01-01'),
    (114, 'Nincs szabály', '1980-01-01');

INSERT INTO `szabalyok` (`horgaszID`, `aktiv`, `eltiltas_kezd`, `eltiltas_bef`)
VALUES
    (101, TRUE, NULL, NULL),
    (102, TRUE, NULL, NULL),
    (103, TRUE, NULL, NULL),
    (104, TRUE, NULL, NULL),
    (105, TRUE, NULL, NULL),
    (106, FALSE, NULL, NULL),
    (107, TRUE, '2026-06-10', '2026-06-15'),
    (108, TRUE, NULL, NULL),
    (109, TRUE, NULL, NULL),
    (110, TRUE, NULL, NULL),
    (111, TRUE, NULL, NULL),
    (112, FALSE, NULL, NULL),
    (113, TRUE, '2026-06-10', '2026-06-15');

INSERT INTO `tagsag` (`horgaszID`, `ev`)
VALUES (101, 2026), (102, 2026), (107, 2026), (109, 2025), (110, 2027), (111, 2026), (111, 2027);

INSERT INTO `teruletek` (`teruletID`, `nev`, `kiemelten_vedett`)
VALUES (101, 'Tó', FALSE), (102, 'Folyó', FALSE), (103, 'Védett tó', TRUE), (104, 'Védett folyó', TRUE);

INSERT INTO `tesztek` (`teszt`, `elvart`, `kapott`)
VALUES
    ('napi, 1 nap', TRUE, elfogadhato(111, 101, 'napi', '2026-06-01', '2026-06-01', NULL)),
    ('napi, 2 nap', FALSE, elfogadhato(111, 101, 'napi', '2026-06-01', '2026-06-02', NULL)),
    ('időszakos, 1 nap', FALSE, elfogadhato(111, 101, 'idoszakos', '2026-06-01', '2026-06-01', NULL)),
    ('időszakos, 2 nap', TRUE, elfogadhato(111, 101, 'idoszakos', '2026-06-01', '2026-06-02', NULL)),
    ('időszakos, 7 nap', TRUE, elfogadhato(111, 101, 'idoszakos', '2026-06-01', '2026-06-07', NULL)),
    ('időszakos, 8 nap', FALSE, elfogadhato(111, 101, 'idoszakos', '2026-06-01', '2026-06-08', NULL)),
    ('éves, december 31-ig', TRUE, elfogadhato(111, 101, 'éves', '2026-06-01', '2026-12-31', NULL)),
    ('éves, december 30-ig', FALSE, elfogadhato(111, 101, 'éves', '2026-06-01', '2026-12-30', NULL)),
    ('éves, következő év végéig', FALSE, elfogadhato(111, 101, 'éves', '2026-06-01', '2027-12-31', NULL)),
    ('ismeretlen típus', FALSE, elfogadhato(111, 101, 'havi', '2026-06-01', '2026-06-01', NULL)),
    ('hiányzó típus', FALSE, elfogadhato(111, 101, NULL, '2026-06-01', '2026-06-01', NULL));

INSERT INTO `tesztek` (`teszt`, `elvart`, `kapott`)
VALUES
    ('napi, kezdet később, mint a vég', FALSE, elfogadhato(101, 101, 'napi', '2026-06-02', '2026-06-01', NULL)),
    ('időszakos, kezdet később, mint a vég', FALSE, elfogadhato(101, 101, 'idoszakos', '2026-06-03', '2026-06-01', NULL)),
    ('éves, kezdet később, mint a vég', FALSE, elfogadhato(111, 101, 'éves', '2027-01-01', '2026-12-31', NULL)),
    ('hiányzó dátum', FALSE, elfogadhato(101, 101, 'napi', NULL, '2026-06-01', NULL)),
    ('inaktív horgász', FALSE, elfogadhato(106, 101, 'napi', '2026-06-01', '2026-06-01', NULL)),
    ('horgász szabályok sor nélkül', FALSE, elfogadhato(114, 101, 'napi', '2026-06-01', '2026-06-01', NULL)),
    ('nem létező terület', FALSE, elfogadhato(101, 999, 'napi', '2026-06-01', '2026-06-01', NULL)),
    ('eltiltás előtti napig', TRUE, elfogadhato(107, 101, 'idoszakos', '2026-06-07', '2026-06-09', NULL)),
    ('eltiltás első napja', FALSE, elfogadhato(107, 101, 'idoszakos', '2026-06-08', '2026-06-10', NULL)),
    ('eltiltás közepe', FALSE, elfogadhato(107, 101, 'idoszakos', '2026-06-12', '2026-06-13', NULL)),
    ('eltiltás utolsó napja', FALSE, elfogadhato(107, 101, 'idoszakos', '2026-06-15', '2026-06-17', NULL)),
    ('eltiltás utáni naptól', TRUE, elfogadhato(107, 101, 'idoszakos', '2026-06-16', '2026-06-17', NULL)),
    ('éves engedély eltiltással', FALSE, elfogadhato(107, 101, 'éves', '2026-01-01', '2026-12-31', NULL));

INSERT INTO `tesztek` (`teszt`, `elvart`, `kapott`)
VALUES
    ('napi, adott évi tagdíj nélkül', TRUE, elfogadhato(109, 101, 'napi', '2026-06-01', '2026-06-01', NULL)),
    ('időszakos, adott évi tagdíj nélkül', FALSE, elfogadhato(109, 101, 'idoszakos', '2026-06-01', '2026-06-02', NULL)),
    ('éves, adott évi tagdíj nélkül', FALSE, elfogadhato(109, 101, 'éves', '2026-06-01', '2026-12-31', NULL)),
    ('két évet érint, csak az első évi tagdíj', FALSE, elfogadhato(101, 101, 'idoszakos', '2026-12-30', '2027-01-02', NULL)),
    ('két évet érint, csak a második évi tagdíj', FALSE, elfogadhato(110, 101, 'idoszakos', '2026-12-30', '2027-01-02', NULL)),
    ('két évet érint, mindkét évi tagdíj', TRUE, elfogadhato(111, 101, 'idoszakos', '2026-12-30', '2027-01-02', NULL));

INSERT INTO `engedelyek` (`horgaszID`, `teruletID`, `tipus`, `kezdet`, `veg`)
VALUES
    (101, 101, 'idoszakos', '2026-06-10', '2026-06-14'),
    (111, 101, 'éves', '2026-03-01', '2026-12-31');

INSERT INTO `tesztek` (`teszt`, `elvart`, `kapott`)
VALUES
    ('a meglévő előtti napig', TRUE, elfogadhato(101, 101, 'idoszakos', '2026-06-08', '2026-06-09', NULL)),
    ('a meglévő első napja', FALSE, elfogadhato(101, 101, 'idoszakos', '2026-06-08', '2026-06-10', NULL)),
    ('a meglévőn belül', FALSE, elfogadhato(101, 101, 'napi', '2026-06-12', '2026-06-12', NULL)),
    ('a meglévő utolsó napja', FALSE, elfogadhato(101, 101, 'idoszakos', '2026-06-14', '2026-06-15', NULL)),
    ('a meglévő utáni naptól', TRUE, elfogadhato(101, 101, 'idoszakos', '2026-06-15', '2026-06-16', NULL)),
    ('ugyanakkor más területre', TRUE, elfogadhato(101, 102, 'napi', '2026-06-12', '2026-06-12', NULL)),
    ('más horgász engedélye nem számít', TRUE, elfogadhato(109, 101, 'napi', '2026-06-12', '2026-06-12', NULL)),
    ('új éves átfedi a meglévőt', FALSE, elfogadhato(101, 101, 'éves', '2026-03-01', '2026-12-31', NULL)),
    ('meglévő éves utolsó napja', FALSE, elfogadhato(111, 101, 'napi', '2026-12-31', '2026-12-31', NULL)),
    ('meglévő éves mellett más területre', TRUE, elfogadhato(111, 102, 'napi', '2026-12-31', '2026-12-31', NULL));

DELETE FROM `engedelyek`;

INSERT INTO `tesztek` (`teszt`, `elvart`, `kapott`)
VALUES
    ('védett, éves (csak 4 nap)', FALSE, elfogadhato(101, 103, 'éves', '2026-12-28', '2026-12-31', NULL)),
    ('védett, 5 nap', TRUE, elfogadhato(101, 103, 'idoszakos', '2026-06-01', '2026-06-05', NULL)),
    ('védett, 6 nap', FALSE, elfogadhato(101, 103, 'idoszakos', '2026-06-01', '2026-06-06', NULL)),
    ('védett, két hónap: 3 + 4 nap', TRUE, elfogadhato(101, 103, 'idoszakos', '2026-06-28', '2026-07-04', NULL)),
    ('védett, két hónap: 6 + 1 nap', FALSE, elfogadhato(101, 103, 'idoszakos', '2026-06-25', '2026-07-01', NULL)),
    ('védett, két hónap: 1 + 6 nap', FALSE, elfogadhato(101, 103, 'idoszakos', '2026-06-30', '2026-07-06', NULL));

INSERT INTO `engedelyek` (`horgaszID`, `teruletID`, `tipus`, `kezdet`, `veg`)
VALUES
    (101, 103, 'idoszakos', '2026-06-01', '2026-06-03'),
    (101, 103, 'idoszakos', '2025-06-20', '2025-06-24'),
    (101, 103, 'idoszakos', '2026-08-20', '2026-08-22'),
    (101, 101, 'idoszakos', '2026-06-10', '2026-06-16'),
    (103, 103, 'idoszakos', '2026-06-10', '2026-06-14');

INSERT INTO `tesztek` (`teszt`, `elvart`, `kapott`)
VALUES
    ('védett, korábbi 3 + új 2 nap', TRUE, elfogadhato(101, 103, 'idoszakos', '2026-06-20', '2026-06-21', NULL)),
    ('védett, korábbi 3 + új 3 nap', FALSE, elfogadhato(101, 103, 'idoszakos', '2026-06-20', '2026-06-22', NULL)),
    ('másik védett terület, korábbi 3 + új 3 nap', FALSE, elfogadhato(101, 104, 'idoszakos', '2026-06-20', '2026-06-22', NULL)),
    ('védett, korábbi 3 + új 2 nap, a többi a következő hónapban', TRUE, elfogadhato(101, 103, 'idoszakos', '2026-06-29', '2026-07-04', NULL)),
    ('védett, új 2 + a hónapban későbbi 3 nap', TRUE, elfogadhato(101, 103, 'idoszakos', '2026-08-01', '2026-08-02', NULL)),
    ('védett, új 3 + a hónapban későbbi 3 nap', FALSE, elfogadhato(101, 103, 'idoszakos', '2026-08-01', '2026-08-03', NULL)),
    ('két védett terület ugyanazon a 3 napon + 2 nap', TRUE, elfogadhato(101, 104, 'idoszakos', '2026-06-01', '2026-06-05', NULL)),
    ('nem védett területen nincs havi korlát', TRUE, elfogadhato(101, 102, 'idoszakos', '2026-06-01', '2026-06-07', NULL));

DELETE FROM `engedelyek`;

INSERT INTO `tesztek` (`teszt`, `elvart`, `kapott`)
VALUES
    ('védett, kísérő nélkül, 14. születésnap előtti nap', FALSE, elfogadhato(102, 103, 'napi', '2028-06-09', '2028-06-09', NULL)),
    ('védett, kísérő nélkül, 14. születésnap', TRUE, elfogadhato(102, 103, 'napi', '2028-06-10', '2028-06-10', NULL)),
    ('gyermek nem védett területen, kísérő nélkül', TRUE, elfogadhato(102, 101, 'napi', '2026-06-01', '2026-06-01', NULL)),
    ('a kísérőnek nincs engedélye', FALSE, elfogadhato(102, 103, 'napi', '2026-06-01', '2026-06-01', 103));

INSERT INTO `engedelyek` (`horgaszID`, `teruletID`, `tipus`, `kezdet`, `veg`)
VALUES
    (103, 103, 'idoszakos', '2026-06-01', '2026-06-02'),
    (103, 103, 'idoszakos', '2026-06-03', '2026-06-04'),
    (108, 103, 'napi', '2026-06-01', '2026-06-01'),
    (112, 103, 'napi', '2026-06-01', '2026-06-01'),
    (113, 103, 'idoszakos', '2026-06-08', '2026-06-11'),
    (113, 103, 'idoszakos', '2026-06-14', '2026-06-17'),
    (101, 104, 'napi', '2026-06-01', '2026-06-01');

INSERT INTO `tesztek` (`teszt`, `elvart`, `kapott`)
VALUES
    ('kísérő engedélye végig érvényes', TRUE, elfogadhato(102, 103, 'idoszakos', '2026-06-01', '2026-06-04', 103)),
    ('kísérő engedélye az első napon hiányzik', FALSE, elfogadhato(102, 103, 'idoszakos', '2026-05-31', '2026-06-04', 103)),
    ('kísérő engedélye az utolsó napon hiányzik', FALSE, elfogadhato(102, 103, 'idoszakos', '2026-06-01', '2026-06-05', 103)),
    ('kísérő nélkül más felnőtt engedélye nem elég', FALSE, elfogadhato(102, 103, 'napi', '2026-06-01', '2026-06-01', NULL)),
    ('a kísérő helyett másnak van engedélye', FALSE, elfogadhato(102, 103, 'napi', '2026-06-01', '2026-06-01', 109)),
    ('a kísérő engedélye más területre szól', FALSE, elfogadhato(102, 103, 'napi', '2026-06-01', '2026-06-01', 101)),
    ('a kísérő aznap 18 éves', TRUE, elfogadhato(102, 103, 'napi', '2026-06-01', '2026-06-01', 103)),
    ('a kísérő másnap lesz 18 éves', FALSE, elfogadhato(102, 103, 'napi', '2026-06-01', '2026-06-01', 108)),
    ('inaktív kísérő', FALSE, elfogadhato(102, 103, 'napi', '2026-06-01', '2026-06-01', 112)),
    ('kísérő az eltiltás előtti napig', TRUE, elfogadhato(102, 103, 'idoszakos', '2026-06-08', '2026-06-09', 113)),
    ('kísérő eltiltásának első napja', FALSE, elfogadhato(102, 103, 'idoszakos', '2026-06-09', '2026-06-10', 113)),
    ('kísérő eltiltásának utolsó napja', FALSE, elfogadhato(102, 103, 'idoszakos', '2026-06-15', '2026-06-16', 113)),
    ('kísérő az eltiltás utáni naptól', TRUE, elfogadhato(102, 103, 'idoszakos', '2026-06-16', '2026-06-17', 113));

INSERT INTO `engedelyek` (`horgaszID`, `teruletID`, `kiseroID`, `tipus`, `kezdet`, `veg`)
VALUES
    (104, 103, 103, 'idoszakos', '2026-06-01', '2026-06-02'),
    (104, 104, 103, 'idoszakos', '2026-06-01', '2026-06-02');

INSERT INTO `tesztek` (`teszt`, `elvart`, `kapott`)
VALUES
    ('a kísérő második gyermeke', TRUE, elfogadhato(102, 103, 'idoszakos', '2026-06-01', '2026-06-04', 103));

INSERT INTO `engedelyek` (`horgaszID`, `teruletID`, `kiseroID`, `tipus`, `kezdet`, `veg`)
VALUES (105, 103, 103, 'idoszakos', '2026-06-02', '2026-06-03');

INSERT INTO `tesztek` (`teszt`, `elvart`, `kapott`)
VALUES
    ('a kísérő harmadik gyermeke aznap', FALSE, elfogadhato(102, 103, 'napi', '2026-06-02', '2026-06-02', 103)),
    ('a kísérő harmadik gyermeke az időszak egyik napján', FALSE, elfogadhato(102, 103, 'idoszakos', '2026-06-01', '2026-06-04', 103)),
    ('más napokon csak két gyermek van', TRUE, elfogadhato(102, 103, 'idoszakos', '2026-06-03', '2026-06-04', 103));

INSERT INTO `engedelyek` (`horgaszID`, `teruletID`, `kiseroID`, `tipus`, `kezdet`, `veg`)
VALUES (102, 104, 103, 'napi', '2026-06-01', '2026-06-01');

INSERT INTO `tesztek` (`teszt`, `elvart`, `kapott`)
VALUES
    ('ugyanaz a gyermek két területen egy gyermek', TRUE, elfogadhato(102, 103, 'napi', '2026-06-01', '2026-06-01', 103));

INSERT IGNORE INTO `horgaszok` (`horgaszID`, `nev`, `szuletesiDatum`)
VALUES
    (201, 'Nemlétező Nándor', '1900-02-29'),
    (202, 'Szökő Szilárd', '2000-02-29'),
    (203, 'Kamu Kamilla', '2023-02-29'),
    (204, 'Négyévente Nóra', '2024-02-29');

INSERT INTO `tesztek` (`teszt`, `elvart`, `kapott`)
VALUES
    ('1900. február 29. nem létezik, Nándor sem született meg', FALSE, (SELECT DAY(`szuletesiDatum`) = 29 FROM `horgaszok` WHERE `horgaszID` = 201)),
    ('2000. február 29. létezik, Szilárd tortát kap', TRUE, (SELECT DAY(`szuletesiDatum`) = 29 FROM `horgaszok` WHERE `horgaszID` = 202)),
    ('2023. február 29. nem létezik, Kamilla lebukott', FALSE, (SELECT DAY(`szuletesiDatum`) = 29 FROM `horgaszok` WHERE `horgaszID` = 203)),
    ('2024. február 29. létezik, Nóra négyévente ünnepel', TRUE, (SELECT DAY(`szuletesiDatum`) = 29 FROM `horgaszok` WHERE `horgaszID` = 204));

SELECT `id`, `teszt`, `elvart`, `kapott`, IF(`elvart` <=> `kapott`, 'OK', 'HIBA') AS `eredmeny`
FROM `tesztek`
ORDER BY `id`;

SELECT COUNT(*) AS `osszes`, SUM(`elvart` <=> `kapott`) AS `sikeres`, SUM(NOT (`elvart` <=> `kapott`)) AS `hibas`
FROM `tesztek`;

ROLLBACK;
