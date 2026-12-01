SET NAMES utf8mb4;

USE `horgaszat`;

DELIMITER //

CREATE FUNCTION `elfogadhato`(p_horgasz INT, p_terulet INT, p_tipus VARCHAR(20), p_kezdet DATE, p_veg DATE, p_kisero INT)
RETURNS BOOLEAN
READS SQL DATA
BEGIN
    DECLARE v_vedett BOOLEAN;
    DECLARE v_szuletes DATE;
    DECLARE v_napok INT;
    DECLARE v_nap DATE;
    DECLARE v_db INT DEFAULT 0;

    SELECT `kiemelten_vedett` INTO v_vedett FROM `teruletek` WHERE `teruletID` = p_terulet;
    SELECT `szuletesiDatum` INTO v_szuletes FROM `horgaszok` WHERE `horgaszID` = p_horgasz;

    IF v_vedett IS NULL OR p_tipus IS NULL OR p_kezdet IS NULL OR p_veg IS NULL OR p_kezdet > p_veg THEN
        RETURN FALSE;
    END IF;

    IF NOT EXISTS (SELECT * FROM `szabalyok` WHERE `horgaszID` = p_horgasz AND `aktiv`) THEN
        RETURN FALSE;
    END IF;

    IF EXISTS (SELECT * FROM `szabalyok` WHERE `horgaszID` = p_horgasz AND `eltiltas_kezd` <= p_veg AND `eltiltas_bef` >= p_kezdet) THEN
        RETURN FALSE;
    END IF;

    SET v_napok = DATEDIFF(p_veg, p_kezdet) + 1;

    IF NOT (p_tipus = 'napi' AND v_napok = 1
        OR p_tipus = 'idoszakos' AND v_napok BETWEEN 2 AND 7
        OR p_tipus = 'éves' AND p_veg = MAKEDATE(YEAR(p_kezdet) + 1, 1) - INTERVAL 1 DAY) THEN
        RETURN FALSE;
    END IF;

    IF p_tipus <> 'napi' AND (
        NOT EXISTS (SELECT * FROM `tagsag` WHERE `horgaszID` = p_horgasz AND `ev` = YEAR(p_kezdet))
        OR NOT EXISTS (SELECT * FROM `tagsag` WHERE `horgaszID` = p_horgasz AND `ev` = YEAR(p_veg))) THEN
        RETURN FALSE;
    END IF;

    IF EXISTS (SELECT * FROM `engedelyek`
        WHERE `horgaszID` = p_horgasz AND `teruletID` = p_terulet AND `kezdet` <= p_veg AND `veg` >= p_kezdet) THEN
        RETURN FALSE;
    END IF;

    IF NOT v_vedett THEN
        RETURN TRUE;
    END IF;

    IF p_tipus = 'éves' THEN
        RETURN FALSE;
    END IF;

    SET v_nap = p_kezdet - INTERVAL (DAY(p_kezdet) - 1) DAY;
    WHILE v_nap <= LAST_DAY(p_veg) DO
        IF DAY(v_nap) = 1 THEN
            SET v_db = 0;
        END IF;

        IF v_nap BETWEEN p_kezdet AND p_veg OR EXISTS (
            SELECT * FROM `engedelyek`
            INNER JOIN `teruletek` ON `engedelyek`.`teruletID` = `teruletek`.`teruletID`
            WHERE `horgaszID` = p_horgasz AND `kiemelten_vedett` AND v_nap BETWEEN `kezdet` AND `veg`) THEN
            SET v_db = v_db + 1;
        END IF;

        IF v_db > 5 THEN
            RETURN FALSE;
        END IF;

        SET v_nap = v_nap + INTERVAL 1 DAY;
    END WHILE;

    IF v_szuletes + INTERVAL 14 YEAR <= p_kezdet THEN
        RETURN TRUE;
    END IF;

    IF NOT EXISTS (
        SELECT * FROM `horgaszok`
        INNER JOIN `szabalyok` ON `horgaszok`.`horgaszID` = `szabalyok`.`horgaszID`
        WHERE `horgaszok`.`horgaszID` = p_kisero AND `aktiv` AND `szuletesiDatum` + INTERVAL 18 YEAR <= p_kezdet) THEN
        RETURN FALSE;
    END IF;

    IF EXISTS (SELECT * FROM `szabalyok` WHERE `horgaszID` = p_kisero AND `eltiltas_kezd` <= p_veg AND `eltiltas_bef` >= p_kezdet) THEN
        RETURN FALSE;
    END IF;

    SET v_nap = p_kezdet;
    WHILE v_nap <= p_veg DO
        IF NOT EXISTS (SELECT * FROM `engedelyek`
            WHERE `horgaszID` = p_kisero AND `teruletID` = p_terulet AND v_nap BETWEEN `kezdet` AND `veg`) THEN
            RETURN FALSE;
        END IF;

        IF (SELECT COUNT(DISTINCT `horgaszID`) FROM `engedelyek`
            WHERE `kiseroID` = p_kisero AND `horgaszID` <> p_horgasz AND v_nap BETWEEN `kezdet` AND `veg`) >= 2 THEN
            RETURN FALSE;
        END IF;

        SET v_nap = v_nap + INTERVAL 1 DAY;
    END WHILE;

    RETURN TRUE;
END //

DELIMITER ;
