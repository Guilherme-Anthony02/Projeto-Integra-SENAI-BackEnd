SET NAMES utf8mb4;
USE gestao_residuos_modelo;
START TRANSACTION;

-- 1. Empresas fictícias
INSERT INTO empresas (id_empresa, razao_social, nome_fantasia, cnpj, email, telefone, cep, logradouro, numero, bairro, cidade, estado, data_cadastro, situacao) VALUES
    (1, 'EcoMetal Teste Ltda', 'EcoMetal Teste', '99000000000001', 'empresa1@example.test', '79900000001', '49000000', 'Rua Fictícia', '100', 'Bairro Teste', 'Aracaju', 'SE', '2026-01-05 08:00:00', 'APROVADA'),
    (2, 'CicloPlast Teste Ltda', 'CicloPlast Teste', '99000000000002', 'empresa2@example.test', '79900000002', '49000000', 'Rua Fictícia', '200', 'Bairro Teste', 'Nossa Senhora do Socorro', 'SE', '2026-01-05 08:00:00', 'APROVADA'),
    (3, 'Papel Circular Teste Ltda', 'Papel Circular Teste', '99000000000003', 'empresa3@example.test', '79900000003', '49000000', 'Rua Fictícia', '300', 'Bairro Teste', 'São Cristóvão', 'SE', '2026-01-05 08:00:00', 'APROVADA'),
    (4, 'Vidro Verde Teste Ltda', 'Vidro Verde Teste', '99000000000004', 'empresa4@example.test', '79900000004', '49000000', 'Rua Fictícia', '400', 'Bairro Teste', 'Aracaju', 'SE', '2026-01-05 08:00:00', 'APROVADA');
-- 2. Usuários de cada empresa (login depende da implementação de hash)
INSERT INTO usuarios (id_usuario, id_empresa, nome, cpf, email, senha, telefone, cargo, data_cadastro, ativo, pode_anunciar) VALUES
    (1, 1, 'Administrador Teste 1', '99000000001', 'administrador1@example.test', 'SEM_HASH_TESTE', '79910000001', 'ADMINISTRADOR', '2026-01-05 08:00:00', 1, 1),
    (2, 1, 'Gestor Teste 1', '99000000002', 'gestor1@example.test', 'SEM_HASH_TESTE', '79910000002', 'GESTOR', '2026-01-05 08:00:00', 1, 1),
    (3, 1, 'Operador Teste 1', '99000000003', 'operador1@example.test', 'SEM_HASH_TESTE', '79910000003', 'OPERADOR', '2026-01-05 08:00:00', 1, 0),
    (4, 2, 'Administrador Teste 2', '99000000004', 'administrador2@example.test', 'SEM_HASH_TESTE', '79910000004', 'ADMINISTRADOR', '2026-01-05 08:00:00', 1, 1),
    (5, 2, 'Gestor Teste 2', '99000000005', 'gestor2@example.test', 'SEM_HASH_TESTE', '79910000005', 'GESTOR', '2026-01-05 08:00:00', 1, 1),
    (6, 2, 'Operador Teste 2', '99000000006', 'operador2@example.test', 'SEM_HASH_TESTE', '79910000006', 'OPERADOR', '2026-01-05 08:00:00', 1, 0),
    (7, 3, 'Administrador Teste 3', '99000000007', 'administrador3@example.test', 'SEM_HASH_TESTE', '79910000007', 'ADMINISTRADOR', '2026-01-05 08:00:00', 1, 1),
    (8, 3, 'Gestor Teste 3', '99000000008', 'gestor3@example.test', 'SEM_HASH_TESTE', '79910000008', 'GESTOR', '2026-01-05 08:00:00', 1, 1),
    (9, 3, 'Operador Teste 3', '99000000009', 'operador3@example.test', 'SEM_HASH_TESTE', '79910000009', 'OPERADOR', '2026-01-05 08:00:00', 1, 0),
    (10, 4, 'Administrador Teste 4', '99000000010', 'administrador4@example.test', 'SEM_HASH_TESTE', '79910000010', 'ADMINISTRADOR', '2026-01-05 08:00:00', 1, 1),
    (11, 4, 'Gestor Teste 4', '99000000011', 'gestor4@example.test', 'SEM_HASH_TESTE', '79910000011', 'GESTOR', '2026-01-05 08:00:00', 1, 1),
    (12, 4, 'Operador Teste 4', '99000000012', 'operador4@example.test', 'SEM_HASH_TESTE', '79910000012', 'OPERADOR', '2026-01-05 08:00:00', 1, 0);
-- 3. Locais de armazenamento
INSERT INTO locais_armazenamento (id_local, id_empresa, nome, descricao, ativo) VALUES
    (1, 1, 'Galpão principal', 'Local fictício da empresa 1', 1),
    (2, 1, 'Área de triagem', 'Local fictício da empresa 1', 1),
    (3, 2, 'Galpão principal', 'Local fictício da empresa 2', 1),
    (4, 2, 'Área de triagem', 'Local fictício da empresa 2', 1),
    (5, 3, 'Galpão principal', 'Local fictício da empresa 3', 1),
    (6, 3, 'Área de triagem', 'Local fictício da empresa 3', 1),
    (7, 4, 'Galpão principal', 'Local fictício da empresa 4', 1),
    (8, 4, 'Área de triagem', 'Local fictício da empresa 4', 1);

-- 4. Resíduos; perigosos e não classificados não são ofertados
INSERT INTO residuos (id_residuo, id_usuario, id_local_armazenamento, nome, descricao, classificacao, unidade_medida, data_cadastro, ativo) VALUES
    (1, 2, 1, 'Sucata de aço', 'Amostra fictícia para testes', 'NAO_PERIGOSO', 'kg', '2026-01-05 08:00:00', 1),
    (2, 2, 1, 'Retalhos de alumínio', 'Amostra fictícia para testes', 'NAO_PERIGOSO', 'kg', '2026-01-05 08:00:00', 1),
    (3, 2, 2, 'Óleo lubrificante usado', 'Amostra fictícia para testes', 'PERIGOSO', 'L', '2026-01-05 08:00:00', 1),
    (4, 5, 3, 'Plástico PET', 'Amostra fictícia para testes', 'NAO_PERIGOSO', 'kg', '2026-01-05 08:00:00', 1),
    (5, 5, 3, 'Plástico PEAD', 'Amostra fictícia para testes', 'NAO_PERIGOSO', 'kg', '2026-01-05 08:00:00', 1),
    (6, 5, 4, 'Embalagens mistas', 'Amostra fictícia para testes', 'NAO_CLASSIFICADO', 'kg', '2026-01-05 08:00:00', 1),
    (7, 8, 5, 'Papelão', 'Amostra fictícia para testes', 'NAO_PERIGOSO', 'kg', '2026-01-05 08:00:00', 1),
    (8, 8, 5, 'Papel branco', 'Amostra fictícia para testes', 'NAO_PERIGOSO', 'kg', '2026-01-05 08:00:00', 1),
    (9, 8, 6, 'Paletes de madeira', 'Amostra fictícia para testes', 'NAO_PERIGOSO', 'unidade', '2026-01-05 08:00:00', 1),
    (10, 11, 7, 'Cacos de vidro', 'Amostra fictícia para testes', 'NAO_PERIGOSO', 'kg', '2026-01-05 08:00:00', 1),
    (11, 11, 7, 'Vidro plano', 'Amostra fictícia para testes', 'NAO_PERIGOSO', 'kg', '2026-01-05 08:00:00', 1),
    (12, 11, 8, 'Lodo de processo', 'Amostra fictícia para testes', 'NAO_CLASSIFICADO', 'kg', '2026-01-05 08:00:00', 1);

-- 5. Lotes com diferentes estados de reaproveitamento
INSERT INTO lotes_residuos (id_lote, id_residuo, quantidade_inicial, data_geracao, status_reaproveitamento) VALUES
    (1, 1, 1000, '2026-01-10', 'ELEGIVEL'),
    (2, 2, 400, '2026-01-10', 'ELEGIVEL'),
    (3, 3, 80, '2026-01-10', 'NAO_ELEGIVEL'),
    (4, 4, 600, '2026-01-10', 'ELEGIVEL'),
    (5, 5, 300, '2026-01-10', 'ELEGIVEL'),
    (6, 6, 120, '2026-01-10', 'PENDENTE'),
    (7, 7, 900, '2026-01-10', 'ELEGIVEL'),
    (8, 8, 200, '2026-01-10', 'ELEGIVEL'),
    (9, 9, 50, '2026-01-10', 'ELEGIVEL'),
    (10, 10, 800, '2026-01-10', 'ELEGIVEL'),
    (11, 11, 350, '2026-01-10', 'ELEGIVEL'),
    (12, 12, 100, '2026-01-10', 'PENDENTE'),
    (13, 1, 500, '2026-01-10', 'ELEGIVEL'),
    (14, 4, 450, '2026-01-10', 'ELEGIVEL'),
    (15, 7, 400, '2026-01-10', 'ELEGIVEL'),
    (16, 10, 300, '2026-01-10', 'ELEGIVEL');

-- 6. Anúncios de venda, troca e doação
INSERT INTO anuncios (id_anuncio, id_lote, titulo, descricao, quantidade_ofertada, preco, data_publicacao, data_expiracao, status, modalidade) VALUES
    (1, 1, 'Sucata de aço - lote 1', 'Oferta fictícia de material industrial', 500, 1000, '2026-01-12 09:00:00', NULL, 'ATIVO', 'VENDA'),
    (2, 2, 'Retalhos de alumínio - lote 2', 'Oferta fictícia de material industrial', 200, 800, '2026-01-12 09:00:00', NULL, 'ATIVO', 'VENDA'),
    (3, 4, 'Plástico PET - lote 4', 'Oferta fictícia de material industrial', 300, 0, '2026-01-12 09:00:00', NULL, 'ATIVO', 'TROCA'),
    (4, 5, 'Plástico PEAD - lote 5', 'Oferta fictícia de material industrial', 150, 0, '2026-01-12 09:00:00', NULL, 'ATIVO', 'DOAÇÃO'),
    (5, 7, 'Papelão - lote 7', 'Oferta fictícia de material industrial', 400, 300, '2026-01-12 09:00:00', NULL, 'ATIVO', 'VENDA'),
    (6, 8, 'Papel branco - lote 8', 'Oferta fictícia de material industrial', 100, 0, '2026-01-12 09:00:00', NULL, 'PAUSADO', 'DOAÇÃO'),
    (7, 9, 'Paletes de madeira - lote 9', 'Oferta fictícia de material industrial', 20, 0, '2026-01-12 09:00:00', NULL, 'ATIVO', 'TROCA'),
    (8, 10, 'Cacos de vidro - lote 10', 'Oferta fictícia de material industrial', 200, 200, '2026-01-12 09:00:00', NULL, 'ENCERRADO', 'VENDA'),
    (9, 11, 'Vidro plano - lote 11', 'Oferta fictícia de material industrial', 100, 0, '2026-01-12 09:00:00', NULL, 'ATIVO', 'DOAÇÃO'),
    (10, 14, 'Plástico PET - lote 14', 'Oferta fictícia de material industrial', 200, 400, '2026-01-12 09:00:00', NULL, 'ATIVO', 'VENDA');

-- 7. Referências de imagens fictícias (não carregam imagens reais)
INSERT INTO imagens_anuncios (id_imagem, id_anuncio, url_imagem, ordem_imagem) VALUES
    (1, 1, 'https://example.test/imagens/anuncio-1.jpg', 1),
    (2, 2, 'https://example.test/imagens/anuncio-2.jpg', 1),
    (3, 3, 'https://example.test/imagens/anuncio-3.jpg', 1),
    (4, 4, 'https://example.test/imagens/anuncio-4.jpg', 1),
    (5, 5, 'https://example.test/imagens/anuncio-5.jpg', 1),
    (6, 6, 'https://example.test/imagens/anuncio-6.jpg', 1),
    (7, 7, 'https://example.test/imagens/anuncio-7.jpg', 1),
    (8, 8, 'https://example.test/imagens/anuncio-8.jpg', 1),
    (9, 9, 'https://example.test/imagens/anuncio-9.jpg', 1),
    (10, 10, 'https://example.test/imagens/anuncio-10.jpg', 1);

-- 8. Negociações em todos os status
INSERT INTO negociacoes (id_negociacao, id_anuncio, id_empresa_solicitante, quantidade_solicitada, valor_negociado, data_solicitacao, data_conclusao, forma_pagamento, status) VALUES
    (1, 1, 2, 100, NULL, '2026-01-15 10:00:00', NULL, NULL, 'PENDENTE'),
    (2, 2, 3, 50, 200, '2026-01-15 10:00:00', NULL, 'PIX', 'ACEITA'),
    (3, 3, 1, 100, NULL, '2026-01-15 10:00:00', '2026-01-20 14:00:00', NULL, 'CONCLUIDA'),
    (4, 4, 4, 50, 0, '2026-01-15 10:00:00', NULL, NULL, 'RECUSADA'),
    (5, 5, 2, 100, 75, '2026-01-15 10:00:00', NULL, 'BOLETO', 'CANCELADA'),
    (6, 8, 3, 200, 200, '2026-01-15 10:00:00', '2026-01-22 10:00:00', 'CRÉDITO', 'CONCLUIDA'),
    (7, 10, 1, 100, 200, '2026-01-15 10:00:00', '2026-01-23 10:00:00', 'DÉBITO', 'CONCLUIDA'),
    (8, 9, 1, 50, 0, '2026-01-15 10:00:00', NULL, NULL, 'ACEITA');

-- 9. Itens; negociação 3 inclui lote de contrapartida da empresa solicitante
INSERT INTO itens_negociacao (id_item, id_negociacao, id_lote, quantidade) VALUES
    (1, 1, 1, 100),
    (2, 2, 2, 50),
    (3, 3, 4, 100),
    (4, 4, 5, 50),
    (5, 5, 7, 100),
    (6, 6, 10, 200),
    (7, 7, 14, 100),
    (8, 8, 11, 50),
    (9, 3, 13, 50);

-- 10. Conversas entre solicitante e anunciante
INSERT INTO mensagens (id_mensagem, id_negociacao, id_usuario, mensagem, data_envio) VALUES
    (1, 1, 5, 'Olá! Gostaria de confirmar as condições do anúncio.', '2026-01-15 10:05:00'),
    (2, 1, 2, 'Olá! Recebemos sua solicitação e vamos verificar.', '2026-01-15 10:15:00'),
    (3, 2, 8, 'Olá! Gostaria de confirmar as condições do anúncio.', '2026-01-15 10:05:00'),
    (4, 2, 2, 'Olá! Recebemos sua solicitação e vamos verificar.', '2026-01-15 10:15:00'),
    (5, 3, 2, 'Olá! Gostaria de confirmar as condições do anúncio.', '2026-01-15 10:05:00'),
    (6, 3, 5, 'Olá! Recebemos sua solicitação e vamos verificar.', '2026-01-15 10:15:00'),
    (7, 4, 11, 'Olá! Gostaria de confirmar as condições do anúncio.', '2026-01-15 10:05:00'),
    (8, 4, 5, 'Olá! Recebemos sua solicitação e vamos verificar.', '2026-01-15 10:15:00'),
    (9, 5, 5, 'Olá! Gostaria de confirmar as condições do anúncio.', '2026-01-15 10:05:00'),
    (10, 5, 8, 'Olá! Recebemos sua solicitação e vamos verificar.', '2026-01-15 10:15:00'),
    (11, 6, 8, 'Olá! Gostaria de confirmar as condições do anúncio.', '2026-01-15 10:05:00'),
    (12, 6, 11, 'Olá! Recebemos sua solicitação e vamos verificar.', '2026-01-15 10:15:00'),
    (13, 7, 2, 'Olá! Gostaria de confirmar as condições do anúncio.', '2026-01-15 10:05:00'),
    (14, 7, 5, 'Olá! Recebemos sua solicitação e vamos verificar.', '2026-01-15 10:15:00'),
    (15, 8, 2, 'Olá! Gostaria de confirmar as condições do anúncio.', '2026-01-15 10:05:00'),
    (16, 8, 11, 'Olá! Recebemos sua solicitação e vamos verificar.', '2026-01-15 10:15:00');

-- 11. Destinações de negociações concluídas
INSERT INTO destinacoes (id_destinacao, id_empresa_remetente, id_empresa_destinataria, tipo_destinacao, data_destinacao) VALUES
    (1, 2, 1, 'REUTILIZAÇÃO', '2026-01-24 09:00:00'),
    (2, 4, 3, 'RECICLAGEM', '2026-01-25 09:00:00');

-- 12. Relacionamento N:M entre destinações e negociações
INSERT INTO destinacoes_negociacoes (id_destinacao, id_negociacao) VALUES
    (1, 3),
    (1, 7),
    (2, 6);

COMMIT;

-- Conferência dos registros após a execução
SELECT 'empresas' AS tabela, COUNT(*) AS total FROM empresas
UNION ALL
SELECT 'usuarios' AS tabela, COUNT(*) AS total FROM usuarios
UNION ALL
SELECT 'locais_armazenamento' AS tabela, COUNT(*) AS total FROM locais_armazenamento
UNION ALL
SELECT 'residuos' AS tabela, COUNT(*) AS total FROM residuos
UNION ALL
SELECT 'lotes_residuos' AS tabela, COUNT(*) AS total FROM lotes_residuos
UNION ALL
SELECT 'anuncios' AS tabela, COUNT(*) AS total FROM anuncios
UNION ALL
SELECT 'imagens_anuncios' AS tabela, COUNT(*) AS total FROM imagens_anuncios
UNION ALL
SELECT 'negociacoes' AS tabela, COUNT(*) AS total FROM negociacoes
UNION ALL
SELECT 'itens_negociacao' AS tabela, COUNT(*) AS total FROM itens_negociacao
UNION ALL
SELECT 'mensagens' AS tabela, COUNT(*) AS total FROM mensagens
UNION ALL
SELECT 'destinacoes' AS tabela, COUNT(*) AS total FROM destinacoes
UNION ALL
SELECT 'destinacoes_negociacoes' AS tabela, COUNT(*) AS total FROM destinacoes_negociacoes;
