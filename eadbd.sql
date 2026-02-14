CREATE DATABASE IF NOT EXISTS ControleDeProducaoDb;
USE ControleDeProducaoDb;

CREATE TABLE Transformadores (
    Id INT NOT NULL AUTO_INCREMENT, -- Substituído IDENTITY por AUTO_INCREMENT
    Status VARCHAR(100) NOT NULL,
    TempoEstimado INT NOT NULL,
    QuantidadeComponente INT NOT NULL,
    DataInicio DATETIME NOT NULL,
    DataConclusao DATETIME DEFAULT NULL,
    PRIMARY KEY (Id) -- Chave primária definida aqui
);