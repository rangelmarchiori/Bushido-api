CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;
ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `categorias` (
    `id` int NOT NULL AUTO_INCREMENT,
    `nome` longtext CHARACTER SET utf8mb4 NOT NULL,
    `idade` int NOT NULL,
    `faixa` longtext CHARACTER SET utf8mb4 NOT NULL,
    `peso_min` double NULL,
    `peso_max` double NULL,
    CONSTRAINT `PK_categorias` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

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

CREATE TABLE `usuarios` (
    `id` int NOT NULL AUTO_INCREMENT,
    `nome` longtext CHARACTER SET utf8mb4 NOT NULL,
    `email` longtext CHARACTER SET utf8mb4 NOT NULL,
    `senha_hash` longtext CHARACTER SET utf8mb4 NOT NULL,
    `role` longtext CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_usuarios` PRIMARY KEY (`id`)
) CHARACTER SET=utf8mb4;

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
    `sexo_biologico` longtext CHARACTER SET utf8mb4 NOT NULL,
    `categoria_fk` int NULL,
    CONSTRAINT `PK_kohais` PRIMARY KEY (`id`),
    CONSTRAINT `FK_kohais_categorias_categoria_fk` FOREIGN KEY (`categoria_fk`) REFERENCES `categorias` (`id`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `categoria_evento` (
    `categoria_fk` int NOT NULL,
    `evento_fk` int NOT NULL,
    CONSTRAINT `PK_categoria_evento` PRIMARY KEY (`categoria_fk`, `evento_fk`),
    CONSTRAINT `FK_categoria_evento_categorias_categoria_fk` FOREIGN KEY (`categoria_fk`) REFERENCES `categorias` (`id`) ON DELETE CASCADE,
    CONSTRAINT `FK_categoria_evento_eventos_evento_fk` FOREIGN KEY (`evento_fk`) REFERENCES `eventos` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `katas` (
    `id` int NOT NULL AUTO_INCREMENT,
    `categoria_fk` int NOT NULL,
    `evento_fk` int NOT NULL,
    `chave` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_katas` PRIMARY KEY (`id`),
    CONSTRAINT `FK_katas_categorias_categoria_fk` FOREIGN KEY (`categoria_fk`) REFERENCES `categorias` (`id`) ON DELETE CASCADE,
    CONSTRAINT `FK_katas_eventos_evento_fk` FOREIGN KEY (`evento_fk`) REFERENCES `eventos` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `kumites` (
    `id` int NOT NULL AUTO_INCREMENT,
    `categoria_fk` int NOT NULL,
    `evento_fk` int NOT NULL,
    `tipo` longtext CHARACTER SET utf8mb4 NOT NULL,
    `chave` longtext CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_kumites` PRIMARY KEY (`id`),
    CONSTRAINT `FK_kumites_categorias_categoria_fk` FOREIGN KEY (`categoria_fk`) REFERENCES `categorias` (`id`) ON DELETE CASCADE,
    CONSTRAINT `FK_kumites_eventos_evento_fk` FOREIGN KEY (`evento_fk`) REFERENCES `eventos` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE TABLE `evento_kohai` (
    `evento_fk` int NOT NULL,
    `kohai_fk` int NOT NULL,
    `identificacao` longtext CHARACTER SET utf8mb4 NOT NULL,
    `status` tinyint(1) NOT NULL,
    CONSTRAINT `PK_evento_kohai` PRIMARY KEY (`evento_fk`, `kohai_fk`),
    CONSTRAINT `FK_evento_kohai_eventos_evento_fk` FOREIGN KEY (`evento_fk`) REFERENCES `eventos` (`id`) ON DELETE CASCADE,
    CONSTRAINT `FK_evento_kohai_kohais_kohai_fk` FOREIGN KEY (`kohai_fk`) REFERENCES `kohais` (`id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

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

CREATE INDEX `IX_categoria_evento_evento_fk` ON `categoria_evento` (`evento_fk`);

CREATE INDEX `IX_evento_kohai_kohai_fk` ON `evento_kohai` (`kohai_fk`);

CREATE INDEX `IX_evento_venda_evento_fk` ON `evento_venda` (`evento_fk`);

CREATE INDEX `IX_katas_categoria_fk` ON `katas` (`categoria_fk`);

CREATE INDEX `IX_katas_evento_fk` ON `katas` (`evento_fk`);

CREATE INDEX `IX_kohais_categoria_fk` ON `kohais` (`categoria_fk`);

CREATE INDEX `IX_kumites_categoria_fk` ON `kumites` (`categoria_fk`);

CREATE INDEX `IX_kumites_evento_fk` ON `kumites` (`evento_fk`);

CREATE INDEX `IX_pagamentos_venda_fk` ON `pagamentos` (`venda_fk`);

CREATE INDEX `IX_vendas_kohai_fk` ON `vendas` (`kohai_fk`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261202020307_ModeloInicial', '9.0.0');

COMMIT;

