CREATE DATABASE redburguer;
USE redburguer;


-- USUARIOS
CREATE TABLE usuarios (
	 id INT AUTO_INCREMENT PRIMARY KEY,
	 nome VARCHAR(100) NOT NULL,
	 senha VARCHAR(255) NOT NULL,
	 email VARCHAR(150) NOT NULL UNIQUE,
	 telefone VARCHAR(20)
);

-- ADMINISTRADORES
CREATE TABLE administradores (
	 id INT AUTO_INCREMENT PRIMARY KEY,
	 nome VARCHAR(100) NOT NULL,
	 senha VARCHAR(255) NOT NULL
);

INSERT INTO administradores 
	(id, nome, senha)
	VALUES (1, 'Edson', '123');

-- ENDERECOS
CREATE TABLE enderecos (
	 id INT AUTO_INCREMENT PRIMARY KEY,
	 usuario_id INT NOT NULL UNIQUE,
	 cep VARCHAR(8) NOT NULL,
	 rua VARCHAR(120) NOT NULL,
	 numero VARCHAR(20) NOT NULL,
	 complemento VARCHAR(100),
	 bairro VARCHAR(80) NOT NULL,
	 cidade VARCHAR(80) NOT NULL,
	 uf VARCHAR(2) NOT NULL,
	 FOREIGN KEY (usuario_id) REFERENCES usuarios(id)
);

-- PRODUTOS
CREATE TABLE produtos (
	 id INT AUTO_INCREMENT PRIMARY KEY,
	 nome VARCHAR(100) NOT NULL,
	preco DECIMAL(10,2) NOT NULL,
	avaliacao DECIMAL(2,1) NOT NULL,
	categoria VARCHAR(30) NOT NULL
);

-- PEDIDOS
CREATE TABLE pedidos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    usuario_id INT NOT NULL,
    produtos_comprados TEXT NOT NULL,
    endereco_entrega VARCHAR(600) NOT NULL,
    status VARCHAR(30) NOT NULL DEFAULT 'Pendente',
    data_hora DATETIME NOT NULL,
    total DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (usuario_id) REFERENCES usuarios(id)
);

-- Combo Red Classic
INSERT INTO produtos
	(id, nome, preco, avaliacao, categoria)
VALUES (
	1, 'Combo Red Classic', 29.90, 4.8, 'classicos'
);

-- Combo Bacon Lovers
INSERT INTO produtos
	(id, nome, preco, avaliacao, categoria)
VALUES (
	2, 'Combo Bacon Lovers', 34.90, 4.9, 'bacon'
);

-- Combo Cheddar Supreme
INSERT INTO produtos
	(id, nome, preco, avaliacao, categoria)
VALUES (
	3, 'Combo Cheddar Supreme', 37.90, 4.9, 'duplo'
);

-- Combo Crispy Chicken
INSERT INTO produtos
	(id, nome, preco, avaliacao, categoria)
VALUES (
	4, 'Combo Crispy Chicken', 27.90, 4.8, 'frango'
);

-- Combo Onion Rings
INSERT INTO produtos
	(id, nome, preco, avaliacao, categoria)
VALUES (
	5, 'Combo Onion Rings', 24.90, 4.7, 'acompanhamentos'
);

-- Combo Sweet Burger
INSERT INTO produtos
	(id, nome, preco, avaliacao, categoria)
VALUES (
	6, 'Combo Sweet Burger', 26.90, 4.8, 'doces'
);

-- Batata e Refri
INSERT INTO produtos
	(id, nome, preco, avaliacao, categoria)
VALUES (
	7, 'Batata + Refri', 12.90, 4.8, 'acompanhamentos'
);

-- Molhos especiais
INSERT INTO produtos
	(id, nome, preco, avaliacao, categoria)
VALUES (
	8, 'Molhos especiais', 4.90, 4.7, 'acompanhamentos'
);

-- Brownie com Sorvete
INSERT INTO produtos
	(id, nome, preco, avaliacao, categoria)
VALUES (
	9, 'Brownie com Sorvete', 16.90, 4.9, 'doces'
);

-- CONSULTAS
-- Ver os nove produtos.
SELECT * FROM produtos;

DESCRIBE redburguer.pedidos;