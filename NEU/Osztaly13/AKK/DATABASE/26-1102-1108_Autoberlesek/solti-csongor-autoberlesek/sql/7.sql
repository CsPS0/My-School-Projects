-- Az sql mappa a containerben /sql neven van felcsatolva (2. feladat).
SOURCE /sql/tablak.sql;
SOURCE /sql/adatok.sql;

-- A berlesek tabla idegen kulcsa az ugyfelek tablara (6. feladat, kapcsolati abra alapjan).
ALTER TABLE `berlesek`
ADD CONSTRAINT `fk_berlesek_ugyfel`
FOREIGN KEY (`ugyfel_id`) REFERENCES `ugyfelek` (`id`)
ON DELETE CASCADE ON UPDATE CASCADE;

