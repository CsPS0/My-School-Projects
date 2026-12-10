CREATE TABLE IF NOT EXISTS `berlesek` (
  `auto_id` INT NOT NULL,
  `ugyfel_id` INT NOT NULL,
  `elvitte` DATETIME NOT NULL,
  `visszahozta` DATETIME DEFAULT NULL,
  PRIMARY KEY (`auto_id`, `ugyfel_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

-- Az ugyfelek tabla csak a 7. feladatban jon letre (tablak.sql), ezert az
-- fk_berlesek_ugyfel idegen kulcsot a 7.sql adja hozza a tabla letrehozasa utan.

