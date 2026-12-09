CREATE DATABASE IF NOT EXISTS vida_em_dia
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;
USE vida_em_dia;
 
-- ---------------------------------------------------------------
-- Conta e acesso (RF01-RF04, RF24, RF25, RF27)
-- ---------------------------------------------------------------
CREATE TABLE usuarios (
  id             INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  nome           VARCHAR(100) NOT NULL,
  email          VARCHAR(150) NOT NULL UNIQUE,
  senha_hash     VARCHAR(255) NOT NULL,                       -- bcrypt
  perfil         ENUM('usuario','admin') NOT NULL DEFAULT 'usuario',
  status         ENUM('ativo','suspenso') NOT NULL DEFAULT 'ativo',
  tema           ENUM('claro','escuro') NOT NULL DEFAULT 'claro',
  modo_dia_ruim  BOOLEAN NOT NULL DEFAULT FALSE,
  criado_em      TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

INSERT INTO vida_em_dia.usuarios (nome, email, senha_hash, perfil)
VALUES ('Administrador', 'admin',
        '$2b$10$0aVxXFqJ4cT8IuXSr.nwX.LQ0rltjkg/6XV4U0rgvPf29l0h5SUzS', 'admin')
ON DUPLICATE KEY UPDATE
        senha_hash = VALUES(senha_hash), perfil = 'admin', status = 'ativo';
 
-- Pedidos de "esqueci minha senha" (RF03)
CREATE TABLE redefinicoes_senha (
  id          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id  INT UNSIGNED NOT NULL,
  token_hash  VARCHAR(255) NOT NULL,
  expira_em   DATETIME NOT NULL,
  usado_em    DATETIME NULL,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE,
  INDEX idx_redefinicao_usuario (usuario_id)
) ENGINE=InnoDB;
 
-- Renovação do login JWT (RNF08)
CREATE TABLE tokens_renovacao (
  id          BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id  INT UNSIGNED NOT NULL,
  token_hash  VARCHAR(255) NOT NULL,
  expira_em   DATETIME NOT NULL,
  revogado    BOOLEAN NOT NULL DEFAULT FALSE,
  criado_em   TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE,
  INDEX idx_renovacao_usuario (usuario_id)
) ENGINE=InnoDB;
 
-- Aparelhos que recebem notificações push do PWA (RF26)
CREATE TABLE inscricoes_push (
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id    INT UNSIGNED NOT NULL,
  endpoint      VARCHAR(500) NOT NULL,
  chave_p256dh  VARCHAR(255) NOT NULL,
  chave_auth    VARCHAR(255) NOT NULL,
  criado_em     TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE,
  INDEX idx_push_usuario (usuario_id)
) ENGINE=InnoDB;
 
-- Módulos ligados ou desligados por usuário (RF25)
CREATE TABLE modulos_usuario (
  usuario_id  INT UNSIGNED NOT NULL,
  modulo      ENUM('habitos','financas','hobbies','sono','agenda','metas',
                   'estudos','compras','desejos','saude','notas') NOT NULL,
  ativo       BOOLEAN NOT NULL DEFAULT TRUE,
  PRIMARY KEY (usuario_id, modulo),
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
-- ---------------------------------------------------------------
-- Hábitos customizáveis (RF05-RF09)
-- Água, sono e exercício são tipos de hábito.
-- ---------------------------------------------------------------
CREATE TABLE habitos_modelo (                                 -- hábitos pré-prontos (admin)
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  nome          VARCHAR(80) NOT NULL,
  tipo          ENUM('sim_nao','quantidade','tempo') NOT NULL,
  unidade       VARCHAR(30) NULL,
  meta_padrao   DECIMAL(10,2) NULL,
  icone         VARCHAR(40) NULL,
  cor           VARCHAR(7) NULL,
  ativo         BOOLEAN NOT NULL DEFAULT TRUE
) ENGINE=InnoDB;
 
CREATE TABLE habitos (
  id             INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id     INT UNSIGNED NOT NULL,
  modelo_id      INT UNSIGNED NULL,
  nome           VARCHAR(80) NOT NULL,
  tipo           ENUM('sim_nao','quantidade','tempo') NOT NULL,
  unidade        VARCHAR(30) NULL,                            -- ex.: copos, minutos
  meta_diaria    DECIMAL(10,2) NULL,
  icone          VARCHAR(40) NULL,
  cor            VARCHAR(7) NULL,
  dias_semana    SET('dom','seg','ter','qua','qui','sex','sab')
                 NOT NULL DEFAULT 'dom,seg,ter,qua,qui,sex,sab',
  arquivado      BOOLEAN NOT NULL DEFAULT FALSE,
  criado_em      TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE,
  FOREIGN KEY (modelo_id) REFERENCES habitos_modelo(id) ON DELETE SET NULL,
  INDEX idx_habitos_usuario (usuario_id, arquivado)
) ENGINE=InnoDB;
 
-- Registro diário: sim/não = 1 ou 0; quantidade e tempo = o valor (RF10, RF11)
CREATE TABLE registros_habito (
  id         BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  habito_id  INT UNSIGNED NOT NULL,
  data       DATE NOT NULL,
  valor      DECIMAL(10,2) NOT NULL DEFAULT 0,
  FOREIGN KEY (habito_id) REFERENCES habitos(id) ON DELETE CASCADE,
  UNIQUE KEY uq_registro_habito_data (habito_id, data)
) ENGINE=InnoDB;
 
-- Dias marcados como "dia ruim": não quebram a sequência (RF24)
CREATE TABLE dias_ruins (
  usuario_id  INT UNSIGNED NOT NULL,
  data        DATE NOT NULL,
  PRIMARY KEY (usuario_id, data),
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
CREATE TABLE lembretes (                                      -- RF26
  id         INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  habito_id  INT UNSIGNED NOT NULL,
  horario    TIME NOT NULL,
  ativo      BOOLEAN NOT NULL DEFAULT TRUE,
  FOREIGN KEY (habito_id) REFERENCES habitos(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
-- ---------------------------------------------------------------
-- Humor e diário (RF12, RF13, RF20)
-- ---------------------------------------------------------------
CREATE TABLE registros_diarios (
  id          BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id  INT UNSIGNED NOT NULL,
  data        DATE NOT NULL,
  humor       VARCHAR(16) NULL,                               -- emoji escolhido
  nota        VARCHAR(255) NULL,
  diario      TEXT NULL,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE,
  UNIQUE KEY uq_registro_diario_data (usuario_id, data)
) ENGINE=InnoDB;
 
-- ---------------------------------------------------------------
-- Finanças (RF15-RF18)
-- ---------------------------------------------------------------
CREATE TABLE categorias (                                     -- usuario_id NULL = categoria padrão (admin)
  id          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id  INT UNSIGNED NULL,
  nome        VARCHAR(60) NOT NULL,
  tipo        ENUM('receita','gasto') NOT NULL,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
CREATE TABLE lancamentos (
  id            BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id    INT UNSIGNED NOT NULL,
  categoria_id  INT UNSIGNED NOT NULL,
  tipo          ENUM('receita','gasto') NOT NULL,
  valor         DECIMAL(12,2) NOT NULL,
  data          DATE NOT NULL,
  descricao     VARCHAR(255) NULL,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE,
  FOREIGN KEY (categoria_id) REFERENCES categorias(id),
  INDEX idx_lancamentos_usuario_data (usuario_id, data)
) ENGINE=InnoDB;
 
CREATE TABLE orcamentos (                                     -- orçamento mensal por categoria
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id    INT UNSIGNED NOT NULL,
  categoria_id  INT UNSIGNED NOT NULL,
  mes           DATE NOT NULL,                                -- sempre o dia 1 do mês
  limite        DECIMAL(12,2) NOT NULL,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE,
  FOREIGN KEY (categoria_id) REFERENCES categorias(id) ON DELETE CASCADE,
  UNIQUE KEY uq_orcamento (usuario_id, categoria_id, mes)
) ENGINE=InnoDB;
 
CREATE TABLE metas_economia (
  id           INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id   INT UNSIGNED NOT NULL,
  nome         VARCHAR(80) NOT NULL,
  valor_alvo   DECIMAL(12,2) NOT NULL,
  valor_atual  DECIMAL(12,2) NOT NULL DEFAULT 0,
  prazo        DATE NULL,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
-- Contas fixas, dentro de Finanças (RF36-RF37)
CREATE TABLE contas_fixas (
  id              INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id      INT UNSIGNED NOT NULL,
  categoria_id    INT UNSIGNED NOT NULL,
  nome            VARCHAR(80) NOT NULL,
  valor           DECIMAL(12,2) NOT NULL,
  dia_vencimento  TINYINT UNSIGNED NOT NULL,                  -- 1 a 31
  ativa           BOOLEAN NOT NULL DEFAULT TRUE,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE,
  FOREIGN KEY (categoria_id) REFERENCES categorias(id)
) ENGINE=InnoDB;
 
CREATE TABLE pagamentos_conta (                               -- pagar gera um lançamento
  id             BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  conta_id       INT UNSIGNED NOT NULL,
  mes            DATE NOT NULL,                               -- dia 1 do mês pago
  lancamento_id  BIGINT UNSIGNED NULL,
  pago_em        DATE NOT NULL,
  FOREIGN KEY (conta_id) REFERENCES contas_fixas(id) ON DELETE CASCADE,
  FOREIGN KEY (lancamento_id) REFERENCES lancamentos(id) ON DELETE SET NULL,
  UNIQUE KEY uq_conta_mes (conta_id, mes)
) ENGINE=InnoDB;
 
-- ---------------------------------------------------------------
-- Hobbies (RF19)
-- ---------------------------------------------------------------
CREATE TABLE hobbies (
  id          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id  INT UNSIGNED NOT NULL,
  nome        VARCHAR(80) NOT NULL,
  arquivado   BOOLEAN NOT NULL DEFAULT FALSE,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
CREATE TABLE registros_hobby (
  id          BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  hobby_id    INT UNSIGNED NOT NULL,
  data        DATE NOT NULL,
  minutos     INT UNSIGNED NULL,
  progresso   VARCHAR(255) NULL,                              -- ex.: livro lido, desenho feito
  FOREIGN KEY (hobby_id) REFERENCES hobbies(id) ON DELETE CASCADE,
  INDEX idx_registro_hobby_data (hobby_id, data)
) ENGINE=InnoDB;
 
-- ---------------------------------------------------------------
-- Agenda (RF29-RF31): compromissos, provas, consultas, exames e aniversários
-- ---------------------------------------------------------------
CREATE TABLE eventos (
  id            BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id    INT UNSIGNED NOT NULL,
  titulo        VARCHAR(120) NOT NULL,
  tipo          ENUM('compromisso','prova','consulta','exame','aniversario') NOT NULL DEFAULT 'compromisso',
  inicio        DATETIME NOT NULL,
  fim           DATETIME NULL,
  dia_inteiro   BOOLEAN NOT NULL DEFAULT FALSE,
  repeticao     ENUM('nenhuma','semanal','mensal','anual') NOT NULL DEFAULT 'nenhuma',
  lembrete_min  INT UNSIGNED NULL,                            -- minutos de antecedência
  descricao     VARCHAR(255) NULL,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE,
  INDEX idx_eventos_usuario_inicio (usuario_id, inicio)
) ENGINE=InnoDB;
 
-- ---------------------------------------------------------------
-- Metas de longo prazo (RF32-RF33)
-- ---------------------------------------------------------------
CREATE TABLE metas (
  id          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id  INT UNSIGNED NOT NULL,
  titulo      VARCHAR(120) NOT NULL,
  prazo       DATE NULL,
  concluida   BOOLEAN NOT NULL DEFAULT FALSE,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
CREATE TABLE marcos_meta (
  id         INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  meta_id    INT UNSIGNED NOT NULL,
  titulo     VARCHAR(120) NOT NULL,
  prazo      DATE NULL,
  concluido  BOOLEAN NOT NULL DEFAULT FALSE,
  FOREIGN KEY (meta_id) REFERENCES metas(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
CREATE TABLE metas_habitos (                                  -- hábitos que ajudam a meta
  meta_id    INT UNSIGNED NOT NULL,
  habito_id  INT UNSIGNED NOT NULL,
  PRIMARY KEY (meta_id, habito_id),
  FOREIGN KEY (meta_id) REFERENCES metas(id) ON DELETE CASCADE,
  FOREIGN KEY (habito_id) REFERENCES habitos(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
-- ---------------------------------------------------------------
-- Estudos (RF34-RF35)
-- ---------------------------------------------------------------
CREATE TABLE materias (
  id          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id  INT UNSIGNED NOT NULL,
  nome        VARCHAR(80) NOT NULL,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
CREATE TABLE itens_estudo (                                   -- provas e trabalhos
  id            INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  materia_id    INT UNSIGNED NOT NULL,
  tipo          ENUM('prova','trabalho') NOT NULL,
  titulo        VARCHAR(120) NOT NULL,
  data_entrega  DATE NULL,
  concluido     BOOLEAN NOT NULL DEFAULT FALSE,
  FOREIGN KEY (materia_id) REFERENCES materias(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
CREATE TABLE registros_estudo (
  id          BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  materia_id  INT UNSIGNED NOT NULL,
  data        DATE NOT NULL,
  minutos     INT UNSIGNED NOT NULL,
  FOREIGN KEY (materia_id) REFERENCES materias(id) ON DELETE CASCADE,
  INDEX idx_registro_estudo_data (materia_id, data)
) ENGINE=InnoDB;
 
-- ---------------------------------------------------------------
-- Lista de compras (RF38-RF39)
-- ---------------------------------------------------------------
CREATE TABLE listas_compras (
  id          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id  INT UNSIGNED NOT NULL,
  nome        VARCHAR(80) NOT NULL,
  criada_em   TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
CREATE TABLE itens_compra (
  id          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  lista_id    INT UNSIGNED NOT NULL,
  nome        VARCHAR(100) NOT NULL,
  quantidade  VARCHAR(30) NULL,
  comprado    BOOLEAN NOT NULL DEFAULT FALSE,
  FOREIGN KEY (lista_id) REFERENCES listas_compras(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
-- ---------------------------------------------------------------
-- Lista de desejos (RF40)
-- ---------------------------------------------------------------
CREATE TABLE desejos (
  id          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id  INT UNSIGNED NOT NULL,
  nome        VARCHAR(100) NOT NULL,
  preco       DECIMAL(12,2) NULL,
  prioridade  ENUM('baixa','media','alta') NOT NULL DEFAULT 'media',
  realizado   BOOLEAN NOT NULL DEFAULT FALSE,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
-- ---------------------------------------------------------------
-- Saúde e remédios (RF41-RF43); consultas e exames ficam em eventos
-- ---------------------------------------------------------------
CREATE TABLE remedios (
  id          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id  INT UNSIGNED NOT NULL,
  nome        VARCHAR(100) NOT NULL,
  dose        VARCHAR(60) NULL,
  inicio      DATE NOT NULL,
  fim         DATE NULL,                                      -- NULL = uso contínuo
  ativo       BOOLEAN NOT NULL DEFAULT TRUE,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
CREATE TABLE horarios_remedio (
  id          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  remedio_id  INT UNSIGNED NOT NULL,
  horario     TIME NOT NULL,
  FOREIGN KEY (remedio_id) REFERENCES remedios(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
CREATE TABLE registros_remedio (
  id          BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  remedio_id  INT UNSIGNED NOT NULL,
  data        DATE NOT NULL,
  horario     TIME NOT NULL,
  tomado      BOOLEAN NOT NULL DEFAULT FALSE,
  FOREIGN KEY (remedio_id) REFERENCES remedios(id) ON DELETE CASCADE,
  UNIQUE KEY uq_dose_remedio (remedio_id, data, horario)
) ENGINE=InnoDB;
 
-- ---------------------------------------------------------------
-- Notas rápidas (RF44-RF45)
-- ---------------------------------------------------------------
CREATE TABLE notas (
  id             INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id     INT UNSIGNED NOT NULL,
  titulo         VARCHAR(120) NULL,
  conteudo       TEXT NOT NULL,
  criada_em      TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  atualizada_em  TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE,
  FULLTEXT KEY ft_notas (titulo, conteudo)                    -- busca por texto
) ENGINE=InnoDB;
 
CREATE TABLE etiquetas (
  id          INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  usuario_id  INT UNSIGNED NOT NULL,
  nome        VARCHAR(40) NOT NULL,
  FOREIGN KEY (usuario_id) REFERENCES usuarios(id) ON DELETE CASCADE,
  UNIQUE KEY uq_etiqueta_usuario (usuario_id, nome)
) ENGINE=InnoDB;
 
CREATE TABLE notas_etiquetas (
  nota_id      INT UNSIGNED NOT NULL,
  etiqueta_id  INT UNSIGNED NOT NULL,
  PRIMARY KEY (nota_id, etiqueta_id),
  FOREIGN KEY (nota_id) REFERENCES notas(id) ON DELETE CASCADE,
  FOREIGN KEY (etiqueta_id) REFERENCES etiquetas(id) ON DELETE CASCADE
) ENGINE=InnoDB;
 
-- ---------------------------------------------------------------
-- Painel administrativo (RF46-RF50)
-- ---------------------------------------------------------------
CREATE TABLE historico_admin (
  id            BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  admin_id      INT UNSIGNED NULL,
  acao          VARCHAR(60) NOT NULL,                         -- ex.: suspender_usuario
  entidade      VARCHAR(40) NULL,
  entidade_id   BIGINT UNSIGNED NULL,
  detalhes      JSON NULL,
  criado_em     TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (admin_id) REFERENCES usuarios(id) ON DELETE SET NULL,
  INDEX idx_historico_data (criado_em)
) ENGINE=InnoDB;
 
-- ---------------------------------------------------------------
-- Dados iniciais (RF09 e categorias padrão)
-- ---------------------------------------------------------------
INSERT INTO habitos_modelo (nome, tipo, unidade, meta_padrao, icone, cor) VALUES
  ('Beber água', 'quantidade', 'copos',   8,  'droplet',  '#3B82F6'),
  ('Dormir',     'quantidade', 'horas',   8,  'moon',     '#6366F1'),
  ('Exercício',  'tempo',      'minutos', 30, 'dumbbell', '#10B981');
 
INSERT INTO categorias (usuario_id, nome, tipo) VALUES
  (NULL, 'Salário',      'receita'),
  (NULL, 'Alimentação',  'gasto'),
  (NULL, 'Transporte',   'gasto'),
  (NULL, 'Moradia',      'gasto'),
  (NULL, 'Lazer',        'gasto'),
  (NULL, 'Saúde',        'gasto');
  
  SHOW DATABASES;
  
  -- ADICIONADO 09\12\2026
USE vida_em_dia;

INSERT INTO habitos (usuario_id, nome, tipo)
SELECT id, 'Beber água', 'quantidade' FROM usuarios WHERE email = 'admin';

INSERT IGNORE INTO modulos_usuario (usuario_id, modulo)
SELECT id, 'habitos' FROM usuarios WHERE email = 'admin';

INSERT INTO vida_em_dia.habitos (usuario_id, nome, tipo)
SELECT id, 'Beber água', 'quantidade'
FROM vida_em_dia.usuarios WHERE email = 'admin';

INSERT INTO vida_em_dia.usuarios (nome, email, senha_hash) VALUES
 ('Ana Souza',   'ana@exemplo.com',   'teste'),
 ('Bruno Lima',  'bruno@exemplo.com', 'teste'),
 ('Carla Nunes', 'carla@exemplo.com', 'teste');
 
 UPDATE vida_em_dia.usuarios SET status = 'suspenso' WHERE email = 'carla@exemplo.com';

INSERT IGNORE INTO vida_em_dia.registros_diarios (usuario_id, data)
SELECT id, CURDATE() FROM vida_em_dia.usuarios
WHERE email IN ('ana@exemplo.com', 'bruno@exemplo.com');

INSERT INTO vida_em_dia.habitos (usuario_id, nome, tipo)
SELECT id, 'Beber água', 'quantidade' FROM vida_em_dia.usuarios WHERE perfil = 'usuario';

INSERT IGNORE INTO vida_em_dia.modulos_usuario (usuario_id, modulo)
SELECT id, 'habitos' FROM vida_em_dia.usuarios WHERE perfil = 'usuario';
