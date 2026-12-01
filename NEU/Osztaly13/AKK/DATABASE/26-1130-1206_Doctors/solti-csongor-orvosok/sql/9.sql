CREATE VIEW `jelentkezesek` AS
SELECT `paciens`, `idopont`, `nev`, `szakterulet`
FROM `idopontok`
LEFT JOIN `orvosok` ON `idopontok`.`orvos_id` = `orvosok`.`id`;
