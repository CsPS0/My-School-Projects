INSERT INTO `idopontok` (`orvos_id`, `paciens`, `idopont`)
VALUES ((SELECT `id` FROM `orvosok` WHERE `nev` = 'Dr. Kovács'), 'Etelka', '2029-01-20 11:15:00');
