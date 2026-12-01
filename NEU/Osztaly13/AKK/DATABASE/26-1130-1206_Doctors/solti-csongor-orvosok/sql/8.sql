CREATE TABLE `idopontok` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `orvos_id` INT,
    `paciens` VARCHAR(50),
    `idopont` DATETIME,
    FOREIGN KEY (`orvos_id`) REFERENCES `orvosok`(`id`)
);
