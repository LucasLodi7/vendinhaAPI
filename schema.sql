-- Script de criação do schema - Vendinha
-- Banco de dados: SQLite

CREATE TABLE IF NOT EXISTS clientes (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    NomeCompleto  TEXT    NOT NULL,
    CPF           TEXT    NOT NULL UNIQUE,
    DataNascimento DATETIME NOT NULL,
    Email         TEXT
);

CREATE TABLE IF NOT EXISTS dividas (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    Valor          DECIMAL(10,2) NOT NULL,
    Paga           INTEGER NOT NULL DEFAULT 0,
    DataCriacao    DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    DataPagamento  DATETIME,
    ClienteId      INTEGER NOT NULL,
    FOREIGN KEY (ClienteId) REFERENCES clientes(Id)
);

-- Exemplos de inserção
INSERT INTO clientes (NomeCompleto, CPF, DataNascimento, Email)
VALUES
    ('João da Silva',  '529.982.247-25', '1990-05-15', 'joao@email.com'),
    ('Maria Oliveira', '275.484.669-10', '1985-03-22', 'maria@email.com');

INSERT INTO dividas (Valor, Paga, ClienteId)
VALUES
    (150.00, 0, 1),
    (80.50,  1, 2);
