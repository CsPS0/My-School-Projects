DROP USER IF EXISTS 'kalman'@'%', 'akos'@'%', 'emese'@'%', 'marika'@'%', 'laszlone'@'%';
DROP ROLE IF EXISTS 'admin', 'recepcios', 'paciens';

CREATE ROLE 'admin', 'recepcios', 'paciens';

GRANT SELECT, INSERT, UPDATE ON `orvosok`.* TO 'admin';
GRANT SELECT, INSERT, UPDATE ON `orvosok`.`idopontok` TO 'recepcios';
GRANT SELECT ON `orvosok`.`orvosok` TO 'recepcios';
GRANT SELECT ON `orvosok`.`jelentkezesek` TO 'paciens';

CREATE USER 'kalman'@'%' IDENTIFIED BY 'kalman';
CREATE USER 'akos'@'%' IDENTIFIED BY 'akos';
CREATE USER 'emese'@'%' IDENTIFIED BY 'emese';
CREATE USER 'marika'@'%' IDENTIFIED BY 'marika';
CREATE USER 'laszlone'@'%' IDENTIFIED BY 'laszlone';

GRANT 'admin' TO 'kalman'@'%';
GRANT 'recepcios' TO 'akos'@'%', 'emese'@'%';
GRANT 'recepcios' TO 'marika'@'%', 'laszlone'@'%';

SET DEFAULT ROLE 'admin' TO 'kalman'@'%';
SET DEFAULT ROLE 'recepcios' TO 'akos'@'%', 'emese'@'%';
SET DEFAULT ROLE 'recepcios' TO 'marika'@'%', 'laszlone'@'%';
