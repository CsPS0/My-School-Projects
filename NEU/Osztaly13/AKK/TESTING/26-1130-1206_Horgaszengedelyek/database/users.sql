CREATE ROLE 'admin', 'horgasz';

GRANT SELECT, INSERT, UPDATE, DELETE, EXECUTE ON `horgaszat`.* TO 'admin';
GRANT SELECT ON `horgaszat`.`teruletek` TO 'horgasz';
GRANT EXECUTE ON `horgaszat`.* TO 'horgasz';

CREATE USER 'alfred'@'%' IDENTIFIED BY 'alfred';
CREATE USER 'bence'@'%' IDENTIFIED BY 'bence';

GRANT 'admin' TO 'alfred'@'%';
GRANT 'horgasz' TO 'bence'@'%';

SET DEFAULT ROLE 'admin' TO 'alfred'@'%';
SET DEFAULT ROLE 'horgasz' TO 'bence'@'%';
