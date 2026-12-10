INSERT INTO jegyek (Tantargy_ID, Jegy, Diak, Tanar)
VALUES
(1, 1, 'Dani', SUBSTRING_INDEX(USER(), '@', 1)),
(2, 4, 'Dani', SUBSTRING_INDEX(USER(), '@', 1)),
(3, 5, 'Dani', SUBSTRING_INDEX(USER(), '@', 1));

-- Ellenőrzés: tud-e a tanár jegyet átírni? Csak SELECT és INSERT joga van,
-- ezért ez a parancs hibát ad (ERROR 1142: UPDATE command denied).
UPDATE jegyek
SET Jegy = 3
WHERE Id = 1;
