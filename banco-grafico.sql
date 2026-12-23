CREATE DATABASE grafico;

USE grafico;

CREATE TABLE tab_gastos (
	id_gasto INT NOT NULL PRIMARY KEY IDENTITY,
    categoria VARCHAR(50) NOT NULL,
    janeiro INT NOT NULL,
    fevereiro INT NOT NULL,
    marco INT NOT NULL
);

INSERT INTO tab_gastos (categoria, janeiro, fevereiro, marco) VALUES
('Água', 120, 130, 180),
('Luz', 250, 280, 320),
('Fone', 100, 100, 100),
('Mercado', 600, 350, 700),
('Carro', 320, 300, 280),
('Escola', 180, 180, 180);



CREATE TABLE tab_produtos (
    id_produto INT NOT NULL PRIMARY KEY IDENTITY,
    nome VARCHAR(100) NOT NULL,
    categoria VARCHAR(50) NOT NULL,
    quantidade INT NOT NULL,
    valor DECIMAL(10,2) NOT NULL
);

INSERT INTO tab_produtos (nome, categoria, quantidade, valor) VALUES
('Teclado', 'Eletrônicos', 50, 35),
('Mouse', 'Eletrônicos', 40, 15),
('Monitor', 'Eletrônicos', 150, 1500),
('Gabinete', 'Eletrônicos', 80, 1000),
('SSD', 'Eletrônicos', 30, 350);

SELECT * FROM tab_gastos;
SELECT * FROM tab_produtos;