CREATE DATABASE bushido;
USE bushido;
CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;
DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    ALTER DATABASE CHARACTER SET utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `eventos` (
        `id` int NOT NULL AUTO_INCREMENT,
        `nome` longtext CHARACTER SET utf8mb4 NOT NULL,
        `data_inicio` date NOT NULL,
        `data_termino` date NOT NULL,
        `hora_inicio_previsto` time(6) NOT NULL,
        `hora_fim_previsto` time(6) NOT NULL,
        `tipo` longtext CHARACTER SET utf8mb4 NOT NULL,
        `convidados` longtext CHARACTER SET utf8mb4 NULL,
        `valor` decimal(65,30) NOT NULL,
        CONSTRAINT `PK_eventos` PRIMARY KEY (`id`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `sexo_biologico` (
        `id` int NOT NULL AUTO_INCREMENT,
        `nome` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        CONSTRAINT `PK_sexo_biologico` PRIMARY KEY (`id`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `usuarios` (
        `id` int NOT NULL AUTO_INCREMENT,
        `nome` longtext CHARACTER SET utf8mb4 NOT NULL,
        `email` longtext CHARACTER SET utf8mb4 NOT NULL,
        `senha_hash` longtext CHARACTER SET utf8mb4 NOT NULL,
        `role` longtext CHARACTER SET utf8mb4 NOT NULL,
        CONSTRAINT `PK_usuarios` PRIMARY KEY (`id`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `categorias` (
        `id` int NOT NULL AUTO_INCREMENT,
        `nome` longtext CHARACTER SET utf8mb4 NOT NULL,
        `idade` int NOT NULL,
        `faixa` varchar(255) CHARACTER SET utf8mb4 NOT NULL,
        `peso_min` double NOT NULL,
        `peso_max` double NOT NULL,
        `sexo_biologico_fk` int NOT NULL,
        CONSTRAINT `PK_categorias` PRIMARY KEY (`id`),
        CONSTRAINT `FK_categorias_sexo_biologico_sexo_biologico_fk` FOREIGN KEY (`sexo_biologico_fk`) REFERENCES `sexo_biologico` (`id`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `categoria_evento` (
        `evento_fk` int NOT NULL,
        `categoria_fk` int NOT NULL,
        CONSTRAINT `PK_categoria_evento` PRIMARY KEY (`evento_fk`, `categoria_fk`),
        CONSTRAINT `FK_categoria_evento_categorias_categoria_fk` FOREIGN KEY (`categoria_fk`) REFERENCES `categorias` (`id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_categoria_evento_eventos_evento_fk` FOREIGN KEY (`evento_fk`) REFERENCES `eventos` (`id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `chave_kata` (
        `id` int NOT NULL AUTO_INCREMENT,
        `evento_fk` int NOT NULL,
        `categoria_fk` int NOT NULL,
        `gerada_em` datetime(6) NOT NULL,
        CONSTRAINT `PK_chave_kata` PRIMARY KEY (`id`),
        CONSTRAINT `FK_chave_kata_categorias_categoria_fk` FOREIGN KEY (`categoria_fk`) REFERENCES `categorias` (`id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_chave_kata_eventos_evento_fk` FOREIGN KEY (`evento_fk`) REFERENCES `eventos` (`id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `kohais` (
        `id` int NOT NULL AUTO_INCREMENT,
        `nome` longtext CHARACTER SET utf8mb4 NOT NULL,
        `data_nascimento` date NOT NULL,
        `faixa` longtext CHARACTER SET utf8mb4 NOT NULL,
        `cpf` longtext CHARACTER SET utf8mb4 NOT NULL,
        `email` longtext CHARACTER SET utf8mb4 NOT NULL,
        `numero` longtext CHARACTER SET utf8mb4 NOT NULL,
        `dojo` longtext CHARACTER SET utf8mb4 NOT NULL,
        `peso` double NOT NULL,
        `altura` double NOT NULL,
        `sexo_biologico_fk` int NOT NULL,
        `categoria_fk` int NULL,
        CONSTRAINT `PK_kohais` PRIMARY KEY (`id`),
        CONSTRAINT `FK_kohais_categorias_categoria_fk` FOREIGN KEY (`categoria_fk`) REFERENCES `categorias` (`id`),
        CONSTRAINT `FK_kohais_sexo_biologico_sexo_biologico_fk` FOREIGN KEY (`sexo_biologico_fk`) REFERENCES `sexo_biologico` (`id`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `kumites` (
        `id` int NOT NULL AUTO_INCREMENT,
        `evento_fk` int NOT NULL,
        `categoria_fk` int NOT NULL,
        `gerada_em` datetime(6) NOT NULL,
        CONSTRAINT `PK_kumites` PRIMARY KEY (`id`),
        CONSTRAINT `FK_kumites_categorias_categoria_fk` FOREIGN KEY (`categoria_fk`) REFERENCES `categorias` (`id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_kumites_eventos_evento_fk` FOREIGN KEY (`evento_fk`) REFERENCES `eventos` (`id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `evento_kohai` (
        `evento_fk` int NOT NULL,
        `kohai_fk` int NOT NULL,
        `identificacao` longtext CHARACTER SET utf8mb4 NOT NULL,
        `status` tinyint(1) NOT NULL,
        CONSTRAINT `PK_evento_kohai` PRIMARY KEY (`evento_fk`, `kohai_fk`),
        CONSTRAINT `FK_evento_kohai_eventos_evento_fk` FOREIGN KEY (`evento_fk`) REFERENCES `eventos` (`id`) ON DELETE CASCADE,
        CONSTRAINT `FK_evento_kohai_kohais_kohai_fk` FOREIGN KEY (`kohai_fk`) REFERENCES `kohais` (`id`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `vendas` (
        `id` int NOT NULL AUTO_INCREMENT,
        `numero_pedido` longtext CHARACTER SET utf8mb4 NOT NULL,
        `data_compra` date NOT NULL,
        `data_prevista_recebimento` date NULL,
        `data_recebimento` date NULL,
        `hora_recebimento` time(6) NULL,
        `codigo_referencia` longtext CHARACTER SET utf8mb4 NULL,
        `categoria_venda` longtext CHARACTER SET utf8mb4 NULL,
        `observacao` longtext CHARACTER SET utf8mb4 NULL,
        `kohai_fk` int NOT NULL,
        CONSTRAINT `PK_vendas` PRIMARY KEY (`id`),
        CONSTRAINT `FK_vendas_kohais_kohai_fk` FOREIGN KEY (`kohai_fk`) REFERENCES `kohais` (`id`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `inscricao_categoria` (
        `id` int NOT NULL AUTO_INCREMENT,
        `evento_fk` int NOT NULL,
        `kohai_fk` int NOT NULL,
        `categoria_fk` int NOT NULL,
        `data_inscricao` datetime(6) NOT NULL,
        CONSTRAINT `PK_inscricao_categoria` PRIMARY KEY (`id`),
        CONSTRAINT `FK_inscricao_categoria_categoria_evento_evento_fk_categoria_fk` FOREIGN KEY (`evento_fk`, `categoria_fk`) REFERENCES `categoria_evento` (`evento_fk`, `categoria_fk`) ON DELETE CASCADE,
        CONSTRAINT `FK_inscricao_categoria_evento_kohai_evento_fk_kohai_fk` FOREIGN KEY (`evento_fk`, `kohai_fk`) REFERENCES `evento_kohai` (`evento_fk`, `kohai_fk`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `evento_venda` (
        `venda_fk` int NOT NULL,
        `evento_fk` int NOT NULL,
        `quantidade_evento` int NOT NULL,
        `valor_unitario` decimal(65,30) NOT NULL,
        `total` decimal(65,30) NOT NULL,
        `valor_desconto` decimal(65,30) NOT NULL,
        CONSTRAINT `PK_evento_venda` PRIMARY KEY (`venda_fk`, `evento_fk`),
        CONSTRAINT `FK_evento_venda_eventos_evento_fk` FOREIGN KEY (`evento_fk`) REFERENCES `eventos` (`id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_evento_venda_vendas_venda_fk` FOREIGN KEY (`venda_fk`) REFERENCES `vendas` (`id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `pagamentos` (
        `id` int NOT NULL AUTO_INCREMENT,
        `tipo_pagamento` longtext CHARACTER SET utf8mb4 NOT NULL,
        `valor_pagar` decimal(65,30) NOT NULL,
        `condicao_pagamento` longtext CHARACTER SET utf8mb4 NOT NULL,
        `vencimento_pagamento` date NOT NULL,
        `pago` tinyint(1) NOT NULL,
        `venda_fk` int NOT NULL,
        CONSTRAINT `PK_pagamentos` PRIMARY KEY (`id`),
        CONSTRAINT `FK_pagamentos_vendas_venda_fk` FOREIGN KEY (`venda_fk`) REFERENCES `vendas` (`id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `luta_kata` (
        `id` int NOT NULL AUTO_INCREMENT,
        `chave_kata_fk` int NOT NULL,
        `rodada` int NOT NULL,
        `ordem` int NOT NULL,
        `inscricao_a_fk` int NULL,
        `inscricao_b_fk` int NULL,
        `vencedor_lado` char(1) CHARACTER SET utf8mb4 NULL,
        `status` int NOT NULL,
        CONSTRAINT `PK_luta_kata` PRIMARY KEY (`id`),
        CONSTRAINT `FK_luta_kata_chave_kata_chave_kata_fk` FOREIGN KEY (`chave_kata_fk`) REFERENCES `chave_kata` (`id`) ON DELETE CASCADE,
        CONSTRAINT `FK_luta_kata_inscricao_categoria_inscricao_a_fk` FOREIGN KEY (`inscricao_a_fk`) REFERENCES `inscricao_categoria` (`id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_luta_kata_inscricao_categoria_inscricao_b_fk` FOREIGN KEY (`inscricao_b_fk`) REFERENCES `inscricao_categoria` (`id`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `luta_kumite` (
        `id` int NOT NULL AUTO_INCREMENT,
        `kumite_fk` int NOT NULL,
        `rodada` int NOT NULL,
        `ordem` int NOT NULL,
        `inscricao_a_fk` int NULL,
        `inscricao_b_fk` int NULL,
        `vencedor_lado` char(1) CHARACTER SET utf8mb4 NULL,
        `placar_a` int NULL,
        `placar_b` int NULL,
        `status` int NOT NULL,
        CONSTRAINT `PK_luta_kumite` PRIMARY KEY (`id`),
        CONSTRAINT `FK_luta_kumite_inscricao_categoria_inscricao_a_fk` FOREIGN KEY (`inscricao_a_fk`) REFERENCES `inscricao_categoria` (`id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_luta_kumite_inscricao_categoria_inscricao_b_fk` FOREIGN KEY (`inscricao_b_fk`) REFERENCES `inscricao_categoria` (`id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_luta_kumite_kumites_kumite_fk` FOREIGN KEY (`kumite_fk`) REFERENCES `kumites` (`id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `apresentacao_kata` (
        `id` int NOT NULL AUTO_INCREMENT,
        `luta_kata_fk` int NOT NULL,
        `inscricao_fk` int NOT NULL,
        `kata` longtext CHARACTER SET utf8mb4 NOT NULL,
        CONSTRAINT `PK_apresentacao_kata` PRIMARY KEY (`id`),
        CONSTRAINT `FK_apresentacao_kata_inscricao_categoria_inscricao_fk` FOREIGN KEY (`inscricao_fk`) REFERENCES `inscricao_categoria` (`id`) ON DELETE RESTRICT,
        CONSTRAINT `FK_apresentacao_kata_luta_kata_luta_kata_fk` FOREIGN KEY (`luta_kata_fk`) REFERENCES `luta_kata` (`id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE TABLE `nota_kata` (
        `id` int NOT NULL AUTO_INCREMENT,
        `apresentacao_fk` int NOT NULL,
        `juiz` int NOT NULL,
        `nota` decimal(3,1) NOT NULL,
        CONSTRAINT `PK_nota_kata` PRIMARY KEY (`id`),
        CONSTRAINT `FK_nota_kata_apresentacao_kata_apresentacao_fk` FOREIGN KEY (`apresentacao_fk`) REFERENCES `apresentacao_kata` (`id`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    INSERT INTO `sexo_biologico` (`id`, `nome`)
    VALUES (1, 'Masculino'),
    (2, 'Feminino');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_apresentacao_kata_inscricao_fk` ON `apresentacao_kata` (`inscricao_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE UNIQUE INDEX `IX_apresentacao_kata_luta_kata_fk_inscricao_fk` ON `apresentacao_kata` (`luta_kata_fk`, `inscricao_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_categoria_evento_categoria_fk` ON `categoria_evento` (`categoria_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE UNIQUE INDEX `IX_categorias_idade_faixa_sexo_biologico_fk_peso_min_peso_max` ON `categorias` (`idade`, `faixa`, `sexo_biologico_fk`, `peso_min`, `peso_max`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_categorias_sexo_biologico_fk` ON `categorias` (`sexo_biologico_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_chave_kata_categoria_fk` ON `chave_kata` (`categoria_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE UNIQUE INDEX `IX_chave_kata_evento_fk_categoria_fk` ON `chave_kata` (`evento_fk`, `categoria_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_evento_kohai_kohai_fk` ON `evento_kohai` (`kohai_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_evento_venda_evento_fk` ON `evento_venda` (`evento_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_inscricao_categoria_evento_fk_categoria_fk` ON `inscricao_categoria` (`evento_fk`, `categoria_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE UNIQUE INDEX `IX_inscricao_categoria_evento_fk_kohai_fk_categoria_fk` ON `inscricao_categoria` (`evento_fk`, `kohai_fk`, `categoria_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_kohais_categoria_fk` ON `kohais` (`categoria_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_kohais_sexo_biologico_fk` ON `kohais` (`sexo_biologico_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_kumites_categoria_fk` ON `kumites` (`categoria_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE UNIQUE INDEX `IX_kumites_evento_fk_categoria_fk` ON `kumites` (`evento_fk`, `categoria_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE UNIQUE INDEX `IX_luta_kata_chave_kata_fk_rodada_ordem` ON `luta_kata` (`chave_kata_fk`, `rodada`, `ordem`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_luta_kata_inscricao_a_fk` ON `luta_kata` (`inscricao_a_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_luta_kata_inscricao_b_fk` ON `luta_kata` (`inscricao_b_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_luta_kumite_inscricao_a_fk` ON `luta_kumite` (`inscricao_a_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_luta_kumite_inscricao_b_fk` ON `luta_kumite` (`inscricao_b_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE UNIQUE INDEX `IX_luta_kumite_kumite_fk_rodada_ordem` ON `luta_kumite` (`kumite_fk`, `rodada`, `ordem`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE UNIQUE INDEX `IX_nota_kata_apresentacao_fk_juiz` ON `nota_kata` (`apresentacao_fk`, `juiz`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_pagamentos_venda_fk` ON `pagamentos` (`venda_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE UNIQUE INDEX `IX_sexo_biologico_nome` ON `sexo_biologico` (`nome`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    CREATE INDEX `IX_vendas_kohai_fk` ON `vendas` (`kohai_fk`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20261203021252_Inicial') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20261203021252_Inicial', '9.0.0');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

