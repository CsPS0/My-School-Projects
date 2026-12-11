-- Foldgaz - adatbazis terv, tablak es import
--
-- Relacios sema (az EK-diagram atalakitasa, 3NF):
--   dolgozok(dolgozo_kod [PK], nev, szuletesi_ev)
--   ugyfelek(ugyfel_kod [PK], nev, szamlazasi_cim)
--   merohelyek(merohely_kod [PK], cim, szerzodes_kelte, ugyfel_kod [FK -> ugyfelek])
--   gazorak(gyari_szam [PK], merohely_kod [FK -> merohelyek])
--   leolvasasok(gyari_szam [PK, FK -> gazorak], leolvasas_datuma [PK], gazora_allas, jelleg, forras, dolgozo_kod [FK -> dolgozok])
--
-- Megjegyzesek:
--   - Egy napon ugyanazt a gazorat nem olvassak le ketszer, ezert (gyari_szam, leolvasas_datuma) a kulcs.
--   - A meroora cseréje miatt egy merohelyhez tobb gazora tartozhat; a leolvasas a gazorahoz kapcsolodik,
--     a merohely es az ugyfel ebbol szarmaztathato (nincs ismetelve).
--   - forras: 'ügyfél', 'becslés' vagy 'dolgozó'; utobbi esetben a dolgozo_kod mondja meg, ki olvasta le.
--   - jelleg: 1 = felszereleskor, 2 = mar felszerelt ora, 0 = leszereleskor.
--   - Az adatok az adat_foldgaz.xls munkalapjairol INSERT utasitasokkal kerulnek be.

DROP DATABASE IF EXISTS `foldgaz`;

CREATE DATABASE `foldgaz` CHARACTER SET utf8 COLLATE utf8_hungarian_ci;

USE `foldgaz`;

CREATE TABLE `dolgozok` (
    `dolgozo_kod` CHAR(3) NOT NULL PRIMARY KEY,
    `nev` VARCHAR(40) NOT NULL,
    `szuletesi_ev` SMALLINT NOT NULL
);

CREATE TABLE `ugyfelek` (
    `ugyfel_kod` CHAR(4) NOT NULL PRIMARY KEY,
    `nev` VARCHAR(40) NOT NULL,
    `szamlazasi_cim` VARCHAR(60) NOT NULL
);

CREATE TABLE `merohelyek` (
    `merohely_kod` CHAR(5) NOT NULL PRIMARY KEY,
    `cim` VARCHAR(60) NOT NULL,
    `szerzodes_kelte` DATE NOT NULL,
    `ugyfel_kod` CHAR(4) NOT NULL,
    FOREIGN KEY (`ugyfel_kod`) REFERENCES `ugyfelek`(`ugyfel_kod`) ON DELETE RESTRICT ON UPDATE CASCADE
);

CREATE TABLE `gazorak` (
    `gyari_szam` VARCHAR(10) NOT NULL PRIMARY KEY,
    `merohely_kod` CHAR(5) NOT NULL,
    FOREIGN KEY (`merohely_kod`) REFERENCES `merohelyek`(`merohely_kod`) ON DELETE RESTRICT ON UPDATE CASCADE
);

CREATE TABLE `leolvasasok` (
    `gyari_szam` VARCHAR(10) NOT NULL,
    `leolvasas_datuma` DATE NOT NULL,
    `gazora_allas` INT NOT NULL,
    `jelleg` TINYINT NOT NULL CHECK (`jelleg` IN (0, 1, 2)),
    `forras` ENUM('ügyfél', 'dolgozó', 'becslés') NOT NULL,
    `dolgozo_kod` CHAR(3) DEFAULT NULL,
    PRIMARY KEY (`gyari_szam`, `leolvasas_datuma`),
    FOREIGN KEY (`gyari_szam`) REFERENCES `gazorak`(`gyari_szam`) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (`dolgozo_kod`) REFERENCES `dolgozok`(`dolgozo_kod`) ON DELETE SET NULL ON UPDATE CASCADE
);

INSERT INTO `dolgozok` (`dolgozo_kod`, `nev`, `szuletesi_ev`) VALUES
('D11', 'Gáz Géza', 1977),
('D12', 'Aladin Albert', 1962),
('D13', 'Ritka Réka', 1957),
('D14', 'Hirtelen Helén', 1963),
('D15', 'Nemes Noémi', 1971),
('D16', 'Csele Csilla', 1984),
('D17', 'Dob Dániel', 1991);

INSERT INTO `ugyfelek` (`ugyfel_kod`, `nev`, `szamlazasi_cim`) VALUES
('U001', 'Czingár Béla', '1181 Budapest  Baross u. 112'),
('U002', 'Balogh Zoltán', '1182 Budapest  Üllői út 234'),
('U003', 'Borsó Bálint', '1181 Budapest Dobozi u. 23'),
('U004', 'Kétházi Károly', '1202 Budapest Fő u. 2'),
('U005', 'Kis Lajos', '2360 Gyál Piac tér 1'),
('U006', 'Kiss Lajos', '2220 Vecsés Káposzta u. 1'),
('U007', 'Dupla Dezső', '2040 Budaörs Őv u. 2'),
('U008', 'Kocsis Mária', '2220 Vecsés Káposzta u. 3'),
('U009', 'Kovács István', '2360 Gyál Jókai u. 3'),
('U011', 'Lakatos Ede', '1201 Budapest Alma u. 1'),
('U012', 'Nagy Éva', '1181 Budapest  Kossuth u. 34'),
('U013', 'Varga Zoltán', '1182 Budapest Dolgozó út 2. I em. 1.'),
('U014', 'Kis Lajos', '1201 Budapest Erzsébet tér 2. fszt 1.'),
('U015', 'Borsós Zoltán', '1181 Budapest Kossuth tér 5'),
('U016', 'Karácsony Zoltán', '1201 Budapest Nap u. 2'),
('U017', 'Balogh Zoltán', '1182 Budapest Üllői út 233'),
('U018', 'Kis Vilmos', '1181 Budapest Baross u. 63'),
('U019', 'Kis Lajos', '1201 Budapest Erzsébet tér 2. fszt 2.');

INSERT INTO `merohelyek` (`merohely_kod`, `cim`, `szerzodes_kelte`, `ugyfel_kod`) VALUES
('M2001', '1181 Budapest  Baross u. 112', '2015-01-12', 'U001'),
('M2002', '1182 Budapest  Üllői út 234', '2015-03-22', 'U002'),
('M2003', '1181 Budapest Dobozi u. 23', '2015-11-21', 'U003'),
('M2004', '1202 Budapest Fő u. 2', '2015-11-22', 'U004'),
('M2005', '1182 Budapest Csörötnek u. 101', '2016-02-14', 'U005'),
('M2006', '1182 Budapest Kis u. 1', '2016-04-05', 'U004'),
('M2007', '1201 Budapest Erzsébet tér 2. fszt 3.', '2016-05-11', 'U006'),
('M2008', '1182 Budapest Dolgozó út 2. I em. 4.', '2016-06-11', 'U007'),
('M2009', '1181 Budapest Szélmalom u. 123/a', '2016-07-28', 'U008'),
('M2010', '1201 Budapest Nagy tér 11', '2016-08-21', 'U009'),
('M2011', '1182 Budapest Üllői út 232', '2016-09-15', 'U007'),
('M2012', '1201 Budapest Alma u. 1', '2016-09-29', 'U011'),
('M2013', '1181 Budapest  Kossuth u. 34', '2016-10-28', 'U012'),
('M2014', '1182 Budapest Dolgozó út 2. I em. 1.', '2016-12-07', 'U013'),
('M2015', '1201 Budapest Erzsébet tér 2. fszt 1.', '2016-12-08', 'U014'),
('M2016', '1181 Budapest Kossuth tér 5', '2016-12-09', 'U015'),
('M2017', '1201 Budapest Nap u. 2', '2016-12-09', 'U016'),
('M2018', '1182 Budapest Üllői út 233', '2016-11-10', 'U017'),
('M2019', '1181 Budapest Baross u. 63', '2016-12-11', 'U018'),
('M2020', '1201 Budapest Erzsébet tér 2. fszt 2.', '2016-12-12', 'U019');

INSERT INTO `gazorak` (`gyari_szam`, `merohely_kod`) VALUES
('G120011', 'M2001'),
('G12063', 'M2002'),
('G113600', 'M2002'),
('G21902', 'M2004'),
('G21313', 'M2003'),
('G011222', 'M2001'),
('G21202', 'M2003'),
('G21987', 'M2005'),
('G22002', 'M2006'),
('G23022', 'M2007'),
('G23104', 'M2008'),
('G23202', 'M2009'),
('G23313', 'M2010'),
('G23402', 'M2011'),
('G23413', 'M2012'),
('G23416', 'M2013'),
('G23431', 'M2018'),
('G23429', 'M2015'),
('G23456', 'M2020'),
('G23445', 'M2019');

INSERT INTO `leolvasasok` (`gyari_szam`, `leolvasas_datuma`, `gazora_allas`, `jelleg`, `forras`, `dolgozo_kod`) VALUES
('G120011', '2015-01-14', 2, 1, 'dolgozó', 'D12'),
('G120011', '2015-02-13', 91, 2, 'ügyfél', NULL),
('G120011', '2015-03-15', 183, 2, 'ügyfél', NULL),
('G12063', '2015-03-24', 0, 1, 'dolgozó', 'D11'),
('G12063', '2015-04-10', 101, 2, 'dolgozó', 'D17'),
('G120011', '2015-04-14', 279, 2, 'ügyfél', NULL),
('G12063', '2015-05-11', 197, 2, 'ügyfél', NULL),
('G120011', '2015-05-14', 300, 2, 'ügyfél', NULL),
('G12063', '2015-06-11', 301, 2, 'ügyfél', NULL),
('G120011', '2015-06-13', 351, 2, 'ügyfél', NULL),
('G12063', '2015-07-12', 399, 2, 'ügyfél', NULL),
('G120011', '2015-07-13', 421, 2, 'dolgozó', 'D15'),
('G120011', '2015-08-12', 421, 2, 'ügyfél', NULL),
('G12063', '2015-08-12', 501, 2, 'ügyfél', NULL),
('G120011', '2015-09-11', 489, 2, 'ügyfél', NULL),
('G12063', '2015-09-12', 603, 2, 'becslés', NULL),
('G120011', '2015-10-11', 500, 2, 'ügyfél', NULL),
('G12063', '2015-10-13', 700, 2, 'ügyfél', NULL),
('G120011', '2015-11-10', 555, 2, 'ügyfél', NULL),
('G12063', '2015-11-13', 808, 0, 'dolgozó', 'D11'),
('G113600', '2015-11-13', 0, 1, 'dolgozó', 'D11'),
('G21902', '2015-11-23', 0, 1, 'dolgozó', 'D11'),
('G21313', '2015-11-25', 13, 1, 'dolgozó', 'D11'),
('G120011', '2015-12-10', 630, 2, 'ügyfél', NULL),
('G21313', '2015-12-12', 83, 2, 'dolgozó', 'D15'),
('G113600', '2015-12-14', 80, 2, 'becslés', NULL),
('G21902', '2015-12-14', 85, 2, 'dolgozó', 'D14'),
('G21313', '2016-01-11', 161, 2, 'dolgozó', 'D15'),
('G120011', '2016-01-12', 718, 0, 'dolgozó', 'D12'),
('G011222', '2016-01-12', 3, 1, 'dolgozó', 'D12'),
('G21313', '2016-01-13', 213, 0, 'dolgozó', 'D12'),
('G21202', '2016-01-13', 2, 1, 'dolgozó', 'D12'),
('G21902', '2016-01-13', 163, 2, 'dolgozó', 'D17'),
('G113600', '2016-01-14', 160, 2, 'becslés', NULL),
('G21202', '2016-02-10', 87, 2, 'dolgozó', 'D15'),
('G011222', '2016-02-11', 63, 2, 'becslés', NULL),
('G21902', '2016-02-12', 255, 2, 'dolgozó', 'D14'),
('G113600', '2016-02-14', 240, 2, 'becslés', NULL),
('G21987', '2016-02-14', 3, 1, 'dolgozó', 'D12'),
('G21202', '2016-03-11', 176, 2, 'dolgozó', 'D15'),
('G011222', '2016-03-12', 123, 2, 'becslés', NULL),
('G21902', '2016-03-13', 332, 2, 'dolgozó', 'D14'),
('G113600', '2016-03-15', 320, 2, 'becslés', NULL),
('G21987', '2016-03-15', 101, 2, 'dolgozó', 'D17'),
('G22002', '2016-04-09', 0, 1, 'dolgozó', 'D11'),
('G21202', '2016-04-10', 251, 2, 'dolgozó', 'D15'),
('G011222', '2016-04-11', 183, 2, 'becslés', NULL),
('G21902', '2016-04-12', 408, 2, 'dolgozó', 'D14'),
('G113600', '2016-04-14', 400, 2, 'becslés', NULL),
('G21987', '2016-04-14', 193, 2, 'dolgozó', 'D17'),
('G011222', '2016-05-11', 243, 2, 'becslés', NULL),
('G21202', '2016-05-11', 303, 2, 'dolgozó', 'D15'),
('G22002', '2016-05-11', 69, 2, 'ügyfél', NULL),
('G21902', '2016-05-12', 471, 2, 'dolgozó', 'D14'),
('G113600', '2016-05-14', 480, 2, 'becslés', NULL),
('G21987', '2016-05-14', 288, 2, 'dolgozó', 'D17'),
('G23022', '2016-05-15', 0, 1, 'dolgozó', 'D11'),
('G011222', '2016-06-10', 303, 2, 'becslés', NULL),
('G23022', '2016-06-10', 1, 2, 'ügyfél', NULL),
('G21202', '2016-06-11', 342, 2, 'dolgozó', 'D15'),
('G21902', '2016-06-11', 524, 2, 'dolgozó', 'D14'),
('G22002', '2016-06-12', 132, 2, 'dolgozó', 'D17'),
('G23104', '2016-06-12', 0, 1, 'dolgozó', 'D12'),
('G113600', '2016-06-13', 560, 2, 'becslés', NULL),
('G21987', '2016-06-13', 340, 2, 'dolgozó', 'D17'),
('G23022', '2016-07-10', 1, 2, 'ügyfél', NULL),
('G21902', '2016-07-11', 569, 2, 'dolgozó', 'D14'),
('G21202', '2016-07-12', 413, 2, 'dolgozó', 'D15'),
('G011222', '2016-07-13', 363, 2, 'becslés', NULL),
('G113600', '2016-07-13', 640, 2, 'becslés', NULL),
('G21987', '2016-07-13', 413, 2, 'dolgozó', 'D17'),
('G23104', '2016-07-13', 1, 2, 'dolgozó', 'D17'),
('G22002', '2016-07-14', 164, 2, 'ügyfél', NULL),
('G21902', '2016-08-10', 613, 2, 'dolgozó', 'D14'),
('G011222', '2016-08-12', 423, 2, 'becslés', NULL),
('G113600', '2016-08-12', 720, 2, 'becslés', NULL),
('G21202', '2016-08-12', 413, 2, 'dolgozó', 'D15'),
('G21987', '2016-08-12', 470, 2, 'dolgozó', 'D17'),
('G23202', '2016-08-12', 1, 1, 'dolgozó', 'D11'),
('G23104', '2016-08-14', 1, 2, 'dolgozó', 'D17'),
('G22002', '2016-08-15', 192, 2, 'ügyfél', NULL),
('G23022', '2016-08-15', 1, 2, 'ügyfél', NULL),
('G23313', '2016-08-31', 0, 1, 'dolgozó', 'D12'),
('G23022', '2016-09-10', 1, 2, 'ügyfél', NULL),
('G011222', '2016-09-11', 483, 2, 'becslés', NULL),
('G113600', '2016-09-11', 800, 2, 'becslés', NULL),
('G21902', '2016-09-11', 681, 2, 'dolgozó', 'D14'),
('G21987', '2016-09-11', 512, 2, 'dolgozó', 'D17'),
('G23313', '2016-09-11', 23, 2, 'ügyfél', NULL),
('G21202', '2016-09-12', 456, 2, 'dolgozó', 'D15'),
('G23202', '2016-09-13', 51, 2, 'dolgozó', 'D15'),
('G22002', '2016-09-14', 213, 2, 'ügyfél', NULL),
('G23104', '2016-09-15', 1, 2, 'dolgozó', 'D17'),
('G23402', '2016-09-29', 0, 1, 'dolgozó', 'D12'),
('G23413', '2016-09-29', 13, 1, 'dolgozó', 'D11'),
('G23202', '2016-10-10', 143, 2, 'dolgozó', 'D17'),
('G23402', '2016-10-10', 16, 2, 'ügyfél', NULL),
('G011222', '2016-10-11', 543, 2, 'becslés', NULL),
('G113600', '2016-10-11', 880, 2, 'becslés', NULL),
('G21987', '2016-10-11', 601, 2, 'dolgozó', 'D17'),
('G23104', '2016-10-11', 64, 2, 'dolgozó', 'D17'),
('G23313', '2016-10-11', 65, 2, 'dolgozó', 'D14'),
('G23022', '2016-10-12', 1, 2, 'ügyfél', NULL),
('G21202', '2016-10-13', 512, 2, 'dolgozó', 'D15'),
('G21902', '2016-10-13', 777, 2, 'dolgozó', 'D14'),
('G23413', '2016-10-13', 63, 2, 'dolgozó', 'D14'),
('G22002', '2016-10-14', 267, 2, 'ügyfél', NULL),
('G23416', '2016-10-29', 1, 1, 'dolgozó', 'D11'),
('G011222', '2016-11-10', 603, 2, 'becslés', NULL),
('G113600', '2016-11-10', 921, 2, 'dolgozó', 'D11'),
('G21902', '2016-11-10', 871, 2, 'dolgozó', 'D14'),
('G21987', '2016-11-10', 709, 2, 'dolgozó', 'D17'),
('G23104', '2016-11-10', 133, 2, 'dolgozó', 'D17'),
('G23416', '2016-11-10', 73, 2, 'dolgozó', 'D15'),
('G23431', '2016-11-10', 0, 1, 'dolgozó', 'D12'),
('G23022', '2016-11-11', 71, 2, 'ügyfél', NULL),
('G23402', '2016-11-11', 79, 2, 'ügyfél', NULL),
('G21202', '2016-11-13', 603, 2, 'dolgozó', 'D15'),
('G22002', '2016-11-13', 358, 2, 'ügyfél', NULL),
('G23413', '2016-11-14', 139, 2, 'dolgozó', 'D14'),
('G23202', '2016-11-15', 261, 2, 'dolgozó', 'D15'),
('G23313', '2016-11-15', 113, 0, 'dolgozó', 'D12'),
('G011222', '2016-12-10', 630, 2, 'dolgozó', 'D15'),
('G113600', '2016-12-10', 1001, 2, 'becslés', NULL),
('G21987', '2016-12-10', 815, 2, 'dolgozó', 'D17'),
('G23104', '2016-12-11', 212, 2, 'dolgozó', 'D17'),
('G23416', '2016-12-11', 151, 2, 'dolgozó', 'D15'),
('G21902', '2016-12-12', 987, 2, 'dolgozó', 'D14'),
('G23202', '2016-12-12', 303, 2, 'dolgozó', 'D15'),
('G23402', '2016-12-12', 156, 2, 'dolgozó', 'D17'),
('G23431', '2016-12-12', 69, 2, 'dolgozó', 'D17'),
('G22002', '2016-12-13', 449, 2, 'dolgozó', 'D17'),
('G21202', '2016-12-14', 698, 2, 'dolgozó', 'D15'),
('G23022', '2016-12-14', 144, 2, 'dolgozó', 'D14'),
('G23429', '2016-12-14', 0, 1, 'dolgozó', 'D12'),
('G23456', '2016-12-14', 3, 1, 'dolgozó', 'D12'),
('G23413', '2016-12-15', 220, 0, 'dolgozó', 'D12'),
('G23445', '2016-12-15', 0, 1, 'dolgozó', 'D11');
