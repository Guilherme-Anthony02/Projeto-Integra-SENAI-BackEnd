-- Esquema atual do ResiControl: local e imagens pertencem ao lote.
-- Execute em um schema novo/vazio; este arquivo não atualiza bancos existentes.

SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0;
SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0;
SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';

-- -----------------------------------------------------
-- Schema gestao_residuos_modelo
-- -----------------------------------------------------
CREATE SCHEMA IF NOT EXISTS `gestao_residuos_modelo` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci ;
USE `gestao_residuos_modelo` ;

-- -----------------------------------------------------
-- Table `gestao_residuos_modelo`.`empresas`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `gestao_residuos_modelo`.`empresas` (
  `id_empresa` INT NOT NULL AUTO_INCREMENT,
  `razao_social` VARCHAR(150) NOT NULL,
  `nome_fantasia` VARCHAR(150) NULL DEFAULT NULL,
  `cnpj` CHAR(14) NOT NULL,
  `email` VARCHAR(150) NOT NULL,
  `telefone` VARCHAR(20) NOT NULL,
  `cep` CHAR(8) NOT NULL,
  `logradouro` VARCHAR(150) NOT NULL,
  `numero` VARCHAR(10) NOT NULL,
  `bairro` VARCHAR(100) NOT NULL,
  `cidade` VARCHAR(100) NOT NULL,
  `estado` CHAR(2) NOT NULL,
  `data_cadastro` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `ativo` TINYINT(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`id_empresa`),
  UNIQUE INDEX `cnpj` (`cnpj` ASC) )
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_unicode_ci;


-- -----------------------------------------------------
-- Table `gestao_residuos_modelo`.`usuarios`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `gestao_residuos_modelo`.`usuarios` (
  `id_usuario` INT NOT NULL AUTO_INCREMENT,
  `id_empresa` INT NOT NULL,
  `nome` VARCHAR(150) NOT NULL,
  `cpf` CHAR(11) NOT NULL,
  `email` VARCHAR(150) NOT NULL,
  `senha` VARCHAR(255) NOT NULL,
  `telefone` VARCHAR(20) NOT NULL,
  `cargo` ENUM('ADMINISTRADOR', 'GESTOR', 'OPERADOR') NOT NULL,
  `data_cadastro` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `ativo` TINYINT(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`id_usuario`),
  UNIQUE INDEX `email` (`email` ASC) ,
  INDEX `id_empresa` (`id_empresa` ASC) ,
  UNIQUE INDEX `cpf_UNIQUE` (`cpf` ASC) ,
  CONSTRAINT `usuarios_ibfk_1`
    FOREIGN KEY (`id_empresa`)
    REFERENCES `gestao_residuos_modelo`.`empresas` (`id_empresa`))
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_unicode_ci;


-- -----------------------------------------------------
-- Table `gestao_residuos_modelo`.`locais_armazenamento`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `gestao_residuos_modelo`.`locais_armazenamento` (
  `id_local` INT NOT NULL AUTO_INCREMENT,
  `id_empresa` INT NOT NULL,
  `nome` VARCHAR(100) NOT NULL,
  `descricao` VARCHAR(255) NOT NULL,
  `ativo` TINYINT(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`id_local`),
  INDEX `id_empresa` (`id_empresa` ASC) ,
  CONSTRAINT `locais_armazenamento_ibfk_1`
    FOREIGN KEY (`id_empresa`)
    REFERENCES `gestao_residuos_modelo`.`empresas` (`id_empresa`))
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_unicode_ci;


-- -----------------------------------------------------
-- Table `gestao_residuos_modelo`.`residuos`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `gestao_residuos_modelo`.`residuos` (
  `id_residuo` INT NOT NULL AUTO_INCREMENT,
  `id_usuario` INT NOT NULL,
  `nome` VARCHAR(150) NOT NULL,
  `descricao` VARCHAR(255) NOT NULL,
  `classificacao` ENUM('PERIGOSO', 'NAO_PERIGOSO', 'NAO_CLASSIFICADO') NOT NULL,
  `unidade_medida` ENUM('kg', 't', 'L', 'm3', 'unidade') NOT NULL,
  `data_cadastro` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `ativo` TINYINT(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`id_residuo`),
  INDEX `fk_residuos_usuarios1_idx` (`id_usuario` ASC) ,
  CONSTRAINT `fk_residuos_usuarios1`
    FOREIGN KEY (`id_usuario`)
    REFERENCES `gestao_residuos_modelo`.`usuarios` (`id_usuario`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_unicode_ci;


-- -----------------------------------------------------
-- Table `gestao_residuos_modelo`.`lotes_residuos`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `gestao_residuos_modelo`.`lotes_residuos` (
  `id_lote` INT NOT NULL AUTO_INCREMENT,
  `id_residuo` INT NOT NULL,
  `id_local_armazenamento` INT NOT NULL,
  `quantidade_inicial` DECIMAL(10,2) NOT NULL,
  `data_geracao` DATE NOT NULL,
  `status_reaproveitamento` ENUM('PENDENTE', 'ELEGIVEL', 'NAO_ELEGIVEL') NOT NULL,
  PRIMARY KEY (`id_lote`),
  INDEX `fk_lotes_residuos_residuos1_idx` (`id_residuo` ASC) ,
  INDEX `fk_lotes_locais_armazenamento_idx` (`id_local_armazenamento` ASC),
  CONSTRAINT `fk_lotes_residuos_residuos1`
    FOREIGN KEY (`id_residuo`)
    REFERENCES `gestao_residuos_modelo`.`residuos` (`id_residuo`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `fk_lotes_locais_armazenamento`
    FOREIGN KEY (`id_local_armazenamento`)
    REFERENCES `gestao_residuos_modelo`.`locais_armazenamento` (`id_local`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_unicode_ci;


-- -----------------------------------------------------
-- Table `gestao_residuos_modelo`.`anuncios`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `gestao_residuos_modelo`.`anuncios` (
  `id_anuncio` INT NOT NULL AUTO_INCREMENT,
  `id_lote` INT NOT NULL,
  `titulo` VARCHAR(150) NOT NULL,
  `descricao` TEXT NOT NULL,
  `quantidade_ofertada` DECIMAL(10,2) NOT NULL,
  `preco` DECIMAL(10,2) NOT NULL,
  `data_publicacao` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `data_expiracao` DATE NULL,
  `status` ENUM('ATIVO', 'PAUSADO', 'ENCERRADO') NOT NULL DEFAULT 'ATIVO',
  `modalidade` ENUM('VENDA', 'DOAÇÃO', 'TROCA') NOT NULL,
  PRIMARY KEY (`id_anuncio`),
  INDEX `id_lote` (`id_lote` ASC) ,
  CONSTRAINT `anuncios_ibfk_1`
    FOREIGN KEY (`id_lote`)
    REFERENCES `gestao_residuos_modelo`.`lotes_residuos` (`id_lote`))
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_unicode_ci;


-- -----------------------------------------------------
-- Table `gestao_residuos_modelo`.`destinacoes`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `gestao_residuos_modelo`.`destinacoes` (
  `id_destinacao` INT NOT NULL AUTO_INCREMENT,
  `id_empresa_remetente` INT NOT NULL,
  `id_empresa_destinataria` INT NOT NULL,
  `tipo_destinacao` ENUM('REUTILIZAÇÃO', 'RECICLAGEM', 'TRATAMENTO') NOT NULL,
  `data_destinacao` DATETIME NOT NULL,
  PRIMARY KEY (`id_destinacao`),
  INDEX `fk_destinacoes_empresas1_idx` (`id_empresa_remetente` ASC) ,
  INDEX `fk_destinacoes_destinataria_idx` (`id_empresa_destinataria` ASC) ,
  CONSTRAINT `fk_destinacoes_empresas1`
    FOREIGN KEY (`id_empresa_remetente`)
    REFERENCES `gestao_residuos_modelo`.`empresas` (`id_empresa`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `fk_destinacoes_destinataria`
    FOREIGN KEY (`id_empresa_destinataria`)
    REFERENCES `gestao_residuos_modelo`.`empresas` (`id_empresa`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_unicode_ci;


-- -----------------------------------------------------
-- Table `gestao_residuos_modelo`.`negociacoes`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `gestao_residuos_modelo`.`negociacoes` (
  `id_negociacao` INT NOT NULL AUTO_INCREMENT,
  `id_anuncio` INT NOT NULL,
  `id_empresa_solicitante` INT NOT NULL,
  `quantidade_solicitada` DECIMAL(12,3) NOT NULL,
  `valor_negociado` DECIMAL(10,2) NULL,
  `data_solicitacao` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `data_conclusao` DATETIME NULL,
  `forma_pagamento` ENUM('PIX', 'BOLETO', 'CRÉDITO', 'DÉBITO') NULL,
  `status` ENUM('PENDENTE', 'ACEITA', 'RECUSADA', 'CONCLUIDA', 'CANCELADA') NOT NULL DEFAULT 'PENDENTE',
  PRIMARY KEY (`id_negociacao`),
  INDEX `id_empresa_solicitante` (`id_empresa_solicitante` ASC) ,
  CONSTRAINT `negociacoes_ibfk_1`
    FOREIGN KEY (`id_anuncio`)
    REFERENCES `gestao_residuos_modelo`.`anuncios` (`id_anuncio`),
  CONSTRAINT `negociacoes_ibfk_2`
    FOREIGN KEY (`id_empresa_solicitante`)
    REFERENCES `gestao_residuos_modelo`.`empresas` (`id_empresa`))
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_unicode_ci;


-- -----------------------------------------------------
-- Table `gestao_residuos_modelo`.`itens_negociacao`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `gestao_residuos_modelo`.`itens_negociacao` (
  `id_item` INT NOT NULL AUTO_INCREMENT,
  `id_negociacao` INT NOT NULL,
  `id_lote` INT NOT NULL,
  `quantidade` DECIMAL(10,2) NOT NULL,
  PRIMARY KEY (`id_item`),
  INDEX `id_negociacao` (`id_negociacao` ASC) ,
  INDEX `id_lote` (`id_lote` ASC) ,
  CONSTRAINT `itens_negociacao_ibfk_1`
    FOREIGN KEY (`id_negociacao`)
    REFERENCES `gestao_residuos_modelo`.`negociacoes` (`id_negociacao`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION,
  CONSTRAINT `itens_negociacao_ibfk_2`
    FOREIGN KEY (`id_lote`)
    REFERENCES `gestao_residuos_modelo`.`lotes_residuos` (`id_lote`))
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_unicode_ci;


-- -----------------------------------------------------
-- Table `gestao_residuos_modelo`.`destinacoes_negociacoes`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `gestao_residuos_modelo`.`destinacoes_negociacoes` (
  `id_destinacao` INT NOT NULL,
  `id_negociacao` INT NOT NULL,
  PRIMARY KEY (`id_destinacao`, `id_negociacao`),
  INDEX `fk_destinacoes_has_negociacoes_negociacoes1_idx` (`id_negociacao` ASC) ,
  INDEX `fk_destinacoes_has_negociacoes_destinacoes1_idx` (`id_destinacao` ASC) ,
  CONSTRAINT `fk_destinacoes_has_negociacoes_destinacoes1`
    FOREIGN KEY (`id_destinacao`)
    REFERENCES `gestao_residuos_modelo`.`destinacoes` (`id_destinacao`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
  CONSTRAINT `fk_destinacoes_has_negociacoes_negociacoes1`
    FOREIGN KEY (`id_negociacao`)
    REFERENCES `gestao_residuos_modelo`.`negociacoes` (`id_negociacao`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_unicode_ci;


-- -----------------------------------------------------
-- Table `gestao_residuos_modelo`.`mensagens`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `gestao_residuos_modelo`.`mensagens` (
  `id_mensagem` INT NOT NULL AUTO_INCREMENT,
  `id_negociacao` INT NOT NULL,
  `id_usuario` INT NOT NULL,
  `mensagem` TEXT NOT NULL,
  `data_envio` DATETIME NOT NULL,
  PRIMARY KEY (`id_mensagem`),
  INDEX `fk_mensagens_negociacoes1_idx` (`id_negociacao` ASC) ,
  INDEX `fk_mensagens_usuarios1_idx` (`id_usuario` ASC) ,
  CONSTRAINT `fk_mensagens_negociacoes1`
    FOREIGN KEY (`id_negociacao`)
    REFERENCES `gestao_residuos_modelo`.`negociacoes` (`id_negociacao`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION,
  CONSTRAINT `fk_mensagens_usuarios1`
    FOREIGN KEY (`id_usuario`)
    REFERENCES `gestao_residuos_modelo`.`usuarios` (`id_usuario`)
    ON DELETE NO ACTION
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


-- -----------------------------------------------------
-- Table `gestao_residuos_modelo`.`imagens_lotes`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `gestao_residuos_modelo`.`imagens_lotes` (
  `id_imagem` INT NOT NULL AUTO_INCREMENT,
  `id_lote` INT NOT NULL,
  `caminho_imagem` VARCHAR(500) NOT NULL,
  `ordem_imagem` INT NOT NULL DEFAULT 0,
  PRIMARY KEY (`id_imagem`),
  INDEX `fk_imagens_lotes_lotes1_idx` (`id_lote` ASC),
  CONSTRAINT `fk_imagens_lotes_lotes1`
    FOREIGN KEY (`id_lote`)
    REFERENCES `gestao_residuos_modelo`.`lotes_residuos` (`id_lote`)
    ON DELETE CASCADE
    ON UPDATE NO ACTION)
ENGINE = InnoDB;


SET SQL_MODE=@OLD_SQL_MODE;
SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS;
SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS;
