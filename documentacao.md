# Documentação do Projeto — Vida em Dia

**Versão:** 1.0  
**Data:** Dezembro de 2026  
**Previsão de conclusão:** Outubro de 2027  
**Equipe:** 3 desenvolvedores  
**Tipo de sistema:** Aplicação web responsiva e Progressive Web App (PWA)

---

# 1. Apresentação do Projeto

O **Vida em Dia** é um aplicativo de organização pessoal desenvolvido para auxiliar os usuários a administrarem diferentes áreas de suas vidas em um único ambiente.

A proposta é oferecer ferramentas para organização da rotina, acompanhamento de hábitos, controle financeiro, estudos, saúde, compromissos e desenvolvimento pessoal.

O sistema será desenvolvido para funcionar em navegadores de computadores e dispositivos móveis, além de oferecer instalação como aplicativo por meio da tecnologia PWA.

O projeto também contará com um painel administrativo exclusivo para desktop, destinado ao gerenciamento da plataforma e ao acompanhamento de métricas gerais de utilização.

# 2. Objetivos

## 2.1 Objetivo geral

Desenvolver uma aplicação que centralize ferramentas de organização pessoal, permitindo que os usuários acompanhem suas atividades, estabeleçam objetivos, controlem suas finanças e monitorem seu desenvolvimento ao longo do tempo.

## 2.2 Objetivos específicos

- Facilitar a criação e o acompanhamento de hábitos.
- Permitir o registro diário de atividades e do humor.
- Auxiliar no controle de receitas, despesas e contas fixas.
- Organizar compromissos, provas, consultas e aniversários.
- Permitir a criação e o acompanhamento de metas pessoais.
- Facilitar a organização dos estudos.
- Acompanhar atividades relacionadas a hobbies.
- Gerenciar listas de compras e desejos.
- Organizar informações sobre medicamentos e horários.
- Disponibilizar notas rápidas para registro de informações.
- Apresentar relatórios e gráficos sobre o desenvolvimento pessoal.
- Oferecer recursos de personalização e bem-estar.
- Disponibilizar ferramentas administrativas para gerenciamento da plataforma.

# 3. Público-alvo

O Vida em Dia será destinado a pessoas que desejam melhorar sua organização pessoal e administrar diferentes responsabilidades em um único aplicativo.

Entre os principais públicos estão:

- Estudantes que precisam organizar matérias, provas e trabalhos.
- Pessoas que desejam desenvolver hábitos saudáveis.
- Usuários que precisam controlar suas finanças.
- Pessoas que desejam acompanhar metas pessoais.
- Usuários que procuram melhorar sua produtividade.
- Pessoas que desejam centralizar compromissos e atividades diárias.

# 4. Tipos de usuários

O sistema terá dois tipos principais de usuários.

## 4.1 Usuário comum

Poderá:

- Criar uma conta e acessar o aplicativo.
- Gerenciar seus hábitos.
- Registrar atividades diárias.
- Controlar suas finanças.
- Organizar compromissos.
- Criar metas pessoais.
- Organizar estudos e hobbies.
- Gerenciar listas de compras e desejos.
- Cadastrar medicamentos.
- Criar notas rápidas.
- Consultar relatórios e gráficos.
- Personalizar as configurações do aplicativo.

## 4.2 Administrador

Terá acesso a um painel administrativo exclusivo para desktop, podendo:

- Visualizar métricas gerais da plataforma.
- Consultar e gerenciar usuários.
- Suspender e excluir contas.
- Gerenciar hábitos pré-prontos.
- Gerenciar categorias padrão.
- Consultar o histórico de ações administrativas.

O administrador não terá acesso ao conteúdo pessoal dos usuários, como diário, humor e informações financeiras.

# 5. Descrição dos módulos e funcionalidades

## 5.1 Conta e perfil

Responsável pelo gerenciamento das contas dos usuários.

Funcionalidades:

- Cadastro de usuários.
- Login e autenticação.
- Recuperação de senha.
- Edição das informações do perfil.
- Alteração de senha.
- Exportação dos dados pessoais em CSV.
- Exclusão da conta.
- Encerramento de sessão.

## 5.2 Hábitos

Permite criar e acompanhar hábitos pessoais.

Funcionalidades:

- Cadastro de hábitos personalizados.
- Seleção do tipo de hábito:
  - Sim ou não.
  - Quantidade.
  - Tempo.
- Definição de metas.
- Escolha de ícones e cores.
- Seleção dos dias da semana.
- Cadastro de lembretes.
- Disponibilização de hábitos pré-prontos.
- Acompanhamento do histórico de realização.
- Visualização de sequências de dias consecutivos (streaks).

Os hábitos pré-prontos iniciais serão:

- Beber água.
- Dormir.
- Praticar exercícios.

## 5.3 Check-in diário

Permite registrar informações referentes ao dia.

Funcionalidades:

- Registrar a realização dos hábitos.
- Atualizar quantidades e tempos.
- Registrar o humor utilizando emojis.
- Adicionar uma nota sobre o humor.
- Escrever no diário pessoal.
- Consultar registros anteriores.
- Editar registros de dias anteriores.

## 5.4 Finanças

Responsável pelo controle financeiro pessoal.

Funcionalidades:

- Cadastro de receitas.
- Cadastro de despesas.
- Criação de categorias personalizadas.
- Edição e exclusão de lançamentos.
- Definição de orçamento mensal por categoria.
- Alertas próximos ao limite do orçamento.
- Criação de metas de economia.
- Acompanhamento do saldo.
- Consulta do histórico financeiro.

### 5.4.1 Contas fixas

As contas fixas estarão dentro do módulo Finanças.

Funcionalidades:

- Cadastro de contas recorrentes.
- Informações sobre nome, valor e categoria.
- Definição do dia de vencimento.
- Ativação e desativação de contas.
- Avisos de vencimento.
- Registro do pagamento.
- Geração de lançamento financeiro correspondente ao pagamento.

Exemplos:

- Aluguel.
- Internet.
- Energia elétrica.
- Água.
- Assinaturas.

## 5.5 Agenda e calendário

Responsável pela organização dos compromissos e datas importantes.

Funcionalidades:

- Cadastro de compromissos.
- Cadastro de provas.
- Cadastro de consultas.
- Cadastro de exames.
- Cadastro de aniversários.
- Definição de data e horário.
- Configuração de lembretes.
- Configuração de repetição semanal, mensal ou anual.
- Visualização por dia.
- Visualização por mês.
- Edição e exclusão de eventos.

Os aniversários serão cadastrados como eventos com repetição anual.

## 5.6 Metas de longo prazo

Permite criar objetivos pessoais e acompanhar sua evolução.

Funcionalidades:

- Cadastro de metas.
- Definição de título e descrição.
- Definição de prazo.
- Divisão da meta em marcos.
- Acompanhamento do progresso.
- Associação de hábitos às metas.
- Atualização dos marcos concluídos.
- Visualização do percentual de progresso.

## 5.7 Estudos

Responsável pela organização da vida acadêmica.

Funcionalidades:

- Cadastro de matérias.
- Cadastro de provas.
- Cadastro de trabalhos.
- Definição de datas de entrega.
- Registro de horas estudadas.
- Associação do tempo estudado às matérias.
- Acompanhamento do histórico de estudos.

## 5.8 Hobbies

Permite acompanhar atividades realizadas por lazer e desenvolvimento pessoal.

Funcionalidades:

- Cadastro de hobbies.
- Registro do tempo dedicado.
- Registro das atividades realizadas.
- Acompanhamento do progresso.
- Consulta ao histórico de atividades.

Exemplos:

- Leitura.
- Desenho.
- Música.
- Atividades físicas.
- Aprendizado de novos idiomas.

## 5.9 Lista de compras

Permite organizar produtos que precisam ser adquiridos.

Funcionalidades:

- Criar listas de compras.
- Adicionar itens.
- Editar itens.
- Excluir itens.
- Marcar itens como comprados.
- Reutilizar listas anteriores.

## 5.10 Lista de desejos

Permite organizar produtos ou objetivos de compra.

Funcionalidades:

- Cadastrar itens desejados.
- Informar nome e descrição.
- Registrar preço estimado.
- Definir prioridade.
- Editar e excluir itens.
- Marcar itens como realizados.
- Consultar desejos pendentes e concluídos.

## 5.11 Saúde e medicamentos

Responsável pelo acompanhamento de medicamentos e informações relacionadas à saúde.

Funcionalidades:

- Cadastrar medicamentos.
- Informar nome e dosagem.
- Definir horários.
- Definir duração do uso.
- Configurar lembretes.
- Registrar doses tomadas.
- Consultar histórico de doses.
- Consultar consultas e exames cadastrados na Agenda.

O aplicativo terá finalidade organizacional e não substituirá orientações médicas ou prescrições profissionais.

## 5.12 Notas rápidas

Permite armazenar informações e ideias pessoais.

Funcionalidades:

- Criar notas.
- Editar notas.
- Excluir notas.
- Adicionar etiquetas.
- Pesquisar notas por texto.
- Organizar notas por etiquetas.

## 5.13 Acompanhamento e relatórios

Responsável por apresentar informações sobre a evolução do usuário.

Funcionalidades:

- Calendário colorido conforme o humor registrado.
- Gráficos semanais.
- Gráficos mensais.
- Acompanhamento de sequências de dias consecutivos.
- Relatório semanal.
- Relatório mensal.
- Comparação entre humor, sono e consumo de água.

## 5.14 Bem-estar e personalização

Oferece recursos para adaptar o aplicativo às necessidades do usuário.

Funcionalidades:

- Modo dia ruim.
- Redução da quantidade de hábitos exibidos no modo dia ruim.
- Preservação das sequências de hábitos durante esse modo.
- Ativação e desativação de módulos.
- Tema claro.
- Tema escuro.
- Configurações pessoais.
- Funcionamento parcialmente offline.
- Instalação como aplicativo PWA.

## 5.15 Painel administrativo

O painel administrativo será exclusivo para computadores.

Funcionalidades:

- Login administrativo.
- Visão geral da plataforma.
- Gerenciamento de usuários.
- Gerenciamento de hábitos pré-prontos.
- Gerenciamento de categorias padrão.
- Consulta de métricas agregadas.
- Histórico de ações administrativas.

### Telas do painel administrativo

**1. Login administrativo**

- Campo de e-mail.
- Campo de senha.
- Validação das credenciais.
- Acesso ao painel após autenticação.

**2. Visão geral**

- Total de usuários.
- Usuários ativos.
- Novos cadastros.
- Hábitos mais utilizados.
- Módulos mais ativados.
- Filtro por período.
- Indicadores gerais de utilização.

**3. Usuários**

- Listagem de usuários.
- Pesquisa por nome ou e-mail.
- Filtro por situação da conta.
- Suspensão de usuários.
- Reativação de usuários suspensos.
- Exclusão de contas.
- Confirmação antes de excluir.

**4. Hábitos pré-prontos**

- Listagem de hábitos padrão.
- Cadastro de novos hábitos.
- Edição de hábitos.
- Remoção de hábitos.

**5. Categorias padrão**

- Listagem de categorias.
- Cadastro de categorias.
- Edição de categorias.
- Remoção de categorias.

**6. Histórico de ações**

- Consulta das ações administrativas.
- Identificação do administrador responsável.
- Identificação da ação realizada.
- Data e horário.
- Filtro por administrador, ação e período.
- Consulta em modo somente leitura.

# 6. Requisitos funcionais

Os requisitos funcionais descrevem as funcionalidades que o sistema deverá oferecer.

## 6.1 Conta e perfil

- **RF01:** O sistema deverá permitir o cadastro de usuários.
- **RF02:** O sistema deverá permitir o login por meio de credenciais válidas.
- **RF03:** O sistema deverá permitir a recuperação de senha.
- **RF04:** O sistema deverá permitir a exclusão da conta e dos dados pessoais associados.
- **RF05:** O sistema deverá permitir a edição das informações do perfil.
- **RF06:** O sistema deverá permitir a exportação dos dados pessoais em formato CSV.

## 6.2 Hábitos

- **RF07:** O sistema deverá permitir cadastrar hábitos personalizados.
- **RF08:** O sistema deverá permitir definir hábitos dos tipos sim/não, quantidade ou tempo.
- **RF09:** O sistema deverá permitir configurar metas, ícones, cores e dias da semana para cada hábito.
- **RF10:** O sistema deverá disponibilizar hábitos pré-prontos.
- **RF11:** O sistema deverá permitir configurar lembretes para os hábitos.
- **RF12:** O sistema deverá armazenar o histórico de realização dos hábitos.

## 6.3 Check-in diário

- **RF13:** O sistema deverá permitir registrar a realização dos hábitos diariamente.
- **RF14:** O sistema deverá permitir registrar o humor utilizando emojis.
- **RF15:** O sistema deverá permitir adicionar observações sobre o humor.
- **RF16:** O sistema deverá disponibilizar um diário pessoal.
- **RF17:** O sistema deverá permitir consultar e editar registros de dias anteriores.

## 6.4 Finanças

- **RF18:** O sistema deverá permitir cadastrar receitas e despesas.
- **RF19:** O sistema deverá permitir criar e gerenciar categorias financeiras.
- **RF20:** O sistema deverá permitir configurar orçamentos mensais por categoria.
- **RF21:** O sistema deverá emitir avisos quando o orçamento estiver próximo do limite.
- **RF22:** O sistema deverá permitir criar e acompanhar metas de economia.
- **RF23:** O sistema deverá permitir cadastrar e gerenciar contas fixas, com vencimentos e recorrência.
- **RF24:** O sistema deverá registrar o pagamento de contas fixas como lançamentos financeiros comuns.

## 6.5 Agenda

- **RF25:** O sistema deverá permitir cadastrar compromissos, provas, consultas, exames e aniversários.
- **RF26:** O sistema deverá permitir configurar repetição de eventos e lembretes.
- **RF27:** O sistema deverá disponibilizar visualizações da agenda por dia e por mês.

## 6.6 Metas de longo prazo

- **RF28:** O sistema deverá permitir cadastrar metas com prazos definidos.
- **RF29:** O sistema deverá permitir dividir metas em marcos e acompanhar seu progresso.
- **RF30:** O sistema deverá permitir associar hábitos às metas cadastradas.

## 6.7 Estudos

- **RF31:** O sistema deverá permitir cadastrar e gerenciar matérias, provas e trabalhos.
- **RF32:** O sistema deverá permitir registrar horas estudadas por matéria.

## 6.8 Hobbies

- **RF33:** O sistema deverá permitir cadastrar e gerenciar hobbies.
- **RF34:** O sistema deverá permitir registrar o tempo dedicado e o progresso das atividades.

## 6.9 Listas

- **RF35:** O sistema deverá permitir criar listas de compras, adicionar itens e marcar itens como comprados.
- **RF36:** O sistema deverá permitir reutilizar listas de compras anteriores.
- **RF37:** O sistema deverá permitir cadastrar desejos com preço e prioridade.
- **RF38:** O sistema deverá permitir marcar desejos como realizados.

## 6.10 Saúde e medicamentos

- **RF39:** O sistema deverá permitir cadastrar medicamentos com dosagem, horários e duração.
- **RF40:** O sistema deverá emitir lembretes de medicamentos e permitir registrar doses tomadas.

## 6.11 Notas rápidas

- **RF41:** O sistema deverá permitir criar, editar e excluir notas rápidas.
- **RF42:** O sistema deverá permitir organizar e pesquisar notas por texto e etiquetas.

## 6.12 Acompanhamento e bem-estar

- **RF43:** O sistema deverá disponibilizar calendário de humor, gráficos e sequências de hábitos.
- **RF44:** O sistema deverá gerar relatórios semanais e mensais com informações de acompanhamento.
- **RF45:** O sistema deverá disponibilizar o modo dia ruim, a personalização dos módulos, temas claro e escuro e funcionamento parcialmente offline.

## 6.13 Painel administrativo

- **RF46:** O administrador deverá acessar o painel administrativo por meio de login próprio, disponível apenas em desktop.
- **RF47:** O administrador deverá poder listar, suspender, reativar e excluir contas de usuários.
- **RF48:** O administrador deverá poder gerenciar hábitos pré-prontos e categorias padrão.
- **RF49:** O administrador deverá visualizar métricas de uso agregadas, sem acesso ao humor, diário ou finanças pessoais dos usuários.
- **RF50:** O sistema deverá registrar o histórico das ações realizadas pelos administradores.

# 7. Requisitos não funcionais

Os requisitos não funcionais definem características de qualidade, segurança, desempenho e funcionamento do sistema.

## 7.1 Usabilidade

- **RNF01:** O sistema deverá possuir interface intuitiva e de fácil utilização.
- **RNF02:** A navegação deverá ser organizada por módulos.
- **RNF03:** As funcionalidades principais deverão ser acessíveis com poucos passos.
- **RNF04:** O sistema deverá apresentar mensagens claras de sucesso, erro e confirmação.

## 7.2 Responsividade e compatibilidade

- **RNF05:** O aplicativo deverá funcionar em computadores, tablets e celulares.
- **RNF06:** A interface deverá se adaptar a diferentes tamanhos de tela.
- **RNF07:** O sistema deverá ser compatível com navegadores modernos.
- **RNF08:** O aplicativo deverá permitir instalação como PWA em dispositivos compatíveis.

## 7.3 Segurança

- **RNF09:** As senhas deverão ser armazenadas utilizando algoritmos seguros de hash.
- **RNF10:** O sistema deverá utilizar autenticação baseada em tokens JWT.
- **RNF11:** As rotas protegidas deverão validar a autenticação e as permissões do usuário.
- **RNF12:** O acesso administrativo deverá possuir controle de autorização específico.
- **RNF13:** A comunicação entre cliente e servidor deverá utilizar HTTPS.
- **RNF14:** O sistema deverá proteger informações pessoais contra acessos não autorizados.
- **RNF15:** O sistema deverá validar os dados recebidos antes de armazená-los.
- **RNF16:** O sistema deverá utilizar mecanismos seguros de renovação e invalidação de sessões.

## 7.4 Desempenho

- **RNF17:** O sistema deverá apresentar tempo de resposta adequado às operações comuns.
- **RNF18:** As consultas ao banco de dados deverão ser otimizadas.
- **RNF19:** O carregamento das telas deverá evitar operações desnecessárias.
- **RNF20:** O sistema deverá suportar o crescimento gradual da quantidade de usuários.

## 7.5 Disponibilidade e funcionamento offline

- **RNF21:** O sistema deverá permanecer disponível sempre que o servidor estiver operacional.
- **RNF22:** O aplicativo deverá oferecer funcionamento parcial sem conexão com a internet.
- **RNF23:** Os dados registrados offline deverão possuir mecanismo de sincronização quando a conexão retornar.
- **RNF24:** O sistema deverá informar ao usuário quando estiver sem conexão.

## 7.6 Manutenibilidade

- **RNF25:** O código deverá ser organizado em módulos.
- **RNF26:** O projeto deverá utilizar padrões de nomenclatura consistentes.
- **RNF27:** O sistema deverá possuir documentação técnica.
- **RNF28:** O código deverá permitir futuras alterações e inclusão de funcionalidades.

## 7.7 Privacidade e proteção de dados

- **RNF29:** O sistema deverá respeitar os princípios da Lei Geral de Proteção de Dados (LGPD).
- **RNF30:** O usuário deverá poder solicitar a exportação e exclusão de seus dados.
- **RNF31:** O painel administrativo deverá apresentar somente informações agregadas quando se tratar de métricas de utilização.
- **RNF32:** Os dados pessoais deverão ser acessíveis somente por usuários autorizados.

## 7.8 Notificações

- **RNF33:** O sistema deverá oferecer notificações para hábitos, agenda e medicamentos nos dispositivos compatíveis.
- **RNF34:** O usuário deverá poder configurar e desativar lembretes.
- **RNF35:** As notificações deverão respeitar os horários configurados pelo usuário e as permissões do dispositivo.

# 8. Regras de negócio

As regras de negócio definem como determinadas funcionalidades deverão funcionar.

- **RN01:** Cada usuário deverá possuir acesso somente aos próprios dados pessoais.
- **RN02:** Cada hábito deverá possuir uma meta e uma configuração de frequência.
- **RN03:** As sequências de hábitos deverão ser calculadas com base nos registros de realização.
- **RN04:** Dias em que um hábito não está programado não deverão interromper sua sequência.
- **RN05:** O modo dia ruim deverá preservar as sequências dos hábitos durante o dia registrado nesse modo.
- **RN06:** O pagamento de uma conta fixa deverá gerar um lançamento financeiro correspondente, evitando duplicidade de despesas.
- **RN07:** Os aniversários deverão possuir repetição anual.
- **RN08:** Consultas e exames poderão ser organizados pela Agenda.
- **RN09:** Medicamentos deverão possuir horários e duração configuráveis.
- **RN10:** O registro de uma dose deverá atualizar o histórico de medicamentos.
- **RN11:** As metas poderão possuir vários marcos.
- **RN12:** Os hábitos poderão ser associados às metas de longo prazo.
- **RN13:** Os orçamentos financeiros deverão considerar os lançamentos vinculados às respectivas categorias.
- **RN14:** Os itens comprados deverão poder ser identificados como concluídos.
- **RN15:** Os itens da lista de desejos deverão possuir preço estimado e prioridade.
- **RN16:** O administrador não poderá consultar o diário, humor ou informações financeiras pessoais dos usuários.
- **RN17:** Todas as ações administrativas relevantes deverão ser registradas no histórico.
- **RN18:** Um administrador não deverá suspender ou excluir a própria conta.
- **RN19:** A exclusão de uma conta deverá remover ou tratar adequadamente os dados pessoais associados, conforme as regras de retenção aplicáveis.
- **RN20:** A desativação de um módulo deverá ocultar suas funcionalidades sem comprometer os dados dos outros módulos.

# 9. Casos de uso

Os casos de uso representam as principais interações entre os usuários e o sistema.

| Código | Caso de uso | Ator |
|---|---|---|
| UC01 | Criar conta | Usuário |
| UC02 | Realizar login | Usuário |
| UC03 | Recuperar senha | Usuário |
| UC04 | Gerenciar perfil | Usuário |
| UC05 | Gerenciar hábitos | Usuário |
| UC06 | Registrar check-in diário | Usuário |
| UC07 | Registrar humor e diário | Usuário |
| UC08 | Gerenciar finanças | Usuário |
| UC09 | Gerenciar contas fixas | Usuário |
| UC10 | Gerenciar agenda | Usuário |
| UC11 | Gerenciar metas | Usuário |
| UC12 | Gerenciar estudos | Usuário |
| UC13 | Gerenciar hobbies | Usuário |
| UC14 | Gerenciar listas de compras | Usuário |
| UC15 | Gerenciar lista de desejos | Usuário |
| UC16 | Gerenciar medicamentos | Usuário |
| UC17 | Gerenciar notas rápidas | Usuário |
| UC18 | Consultar relatórios | Usuário |
| UC19 | Personalizar aplicativo | Usuário |
| UC20 | Gerenciar usuários | Administrador |
| UC21 | Gerenciar hábitos e categorias padrão | Administrador |
| UC22 | Consultar métricas e histórico administrativo | Administrador |

# 10. Estrutura das interfaces

## 10.1 Aplicativo do usuário

O aplicativo deverá possuir uma interface principal com navegação entre os módulos.

### Tela inicial / Dashboard

Deverá apresentar:

- Saudação ao usuário.
- Data atual.
- Resumo dos hábitos do dia.
- Progresso diário.
- Humor registrado.
- Próximos compromissos.
- Resumo financeiro.
- Metas em andamento.
- Atalhos para funcionalidades principais.

### Menu de navegação

Deverá permitir acessar:

- Início.
- Hábitos.
- Check-in diário.
- Finanças.
- Agenda.
- Metas.
- Estudos.
- Hobbies.
- Lista de compras.
- Lista de desejos.
- Saúde e medicamentos.
- Notas rápidas.
- Relatórios.
- Configurações.

O menu poderá ser adaptado para dispositivos móveis, utilizando uma navegação simplificada.

## 10.2 Painel administrativo

O painel deverá possuir menu lateral e as seguintes páginas:

1. Login administrativo.
2. Visão geral.
3. Usuários.
4. Hábitos pré-prontos.
5. Categorias padrão.
6. Histórico de ações.

# 11. Tecnologias previstas

As tecnologias previstas para o desenvolvimento são:

| Tecnologia | Finalidade |
|---|---|
| React | Desenvolvimento da interface |
| Node.js | Ambiente de execução do servidor |
| JavaScript | Linguagem de programação |
| MySQL | Banco de dados relacional |
| JWT | Autenticação e gerenciamento de sessões |
| HTML5 | Estrutura das páginas |
| CSS3 | Estilização e responsividade |
| PWA | Instalação e recursos offline |
| Git e GitHub | Controle de versão e colaboração |

A arquitetura deverá separar o front-end, o back-end e o banco de dados, permitindo manutenção e evolução independentes.

# 12. Segurança e privacidade

O Vida em Dia armazenará informações pessoais e dados que exigem proteção, especialmente informações financeiras e registros relacionados à saúde.

Por esse motivo, deverão ser adotadas as seguintes medidas:

- Armazenamento seguro de senhas.
- Autenticação e autorização de usuários.
- Proteção de rotas e APIs.
- Validação de entradas.
- Comunicação HTTPS.
- Controle de permissões por usuário.
- Proteção contra consultas SQL maliciosas.
- Registro de ações administrativas.
- Restrição de acesso aos dados pessoais.
- Possibilidade de exportação e exclusão de dados.
- Adequação à LGPD.

O administrador terá acesso somente às informações necessárias para a administração da plataforma, sem acesso ao conteúdo pessoal dos usuários.

# 13. Cronograma de desenvolvimento

O projeto está previsto para ser desenvolvido por três integrantes, com conclusão até outubro de 2027.

| Período | Etapa | Atividades |
|---|---|---|
| Nov–Dez/2026 | Fase 1 | Estrutura inicial, banco de dados, cadastro, login, hábitos e check-in |
| Jan–Mar/2027 | Fase 2 | Humor, diário, finanças, contas fixas, relatórios e sequências |
| Abr–Jun/2027 | Fase 3 | Agenda, metas, estudos, hobbies e lembretes |
| Jul–Ago/2027 | Fase 4 | Listas, saúde, medicamentos, notas e painel administrativo |
| Set–Out/2027 | Fase 5 | Testes, correções, documentação e apresentação |

O cronograma poderá ser ajustado conforme a evolução do desenvolvimento e a disponibilidade da equipe.

# 14. Divisão sugerida da equipe

Considerando uma equipe de três integrantes, recomenda-se a seguinte organização:

**Integrante 1 — Front-end**

- Desenvolvimento das interfaces.
- Implementação da responsividade.
- Componentes reutilizáveis.
- Navegação entre módulos.
- Integração com as APIs.

**Integrante 2 — Back-end e banco de dados**

- Desenvolvimento das APIs.
- Implementação das regras de negócio.
- Modelagem e manutenção do banco de dados.
- Autenticação e autorização.
- Segurança das operações.

**Integrante 3 — Integração, módulos e qualidade**

- Desenvolvimento de módulos específicos.
- Integração entre front-end e back-end.
- Implementação do painel administrativo.
- Testes funcionais.
- Documentação e apoio ao deploy.

A divisão é uma sugestão. Os três integrantes deverão participar das decisões técnicas, revisões de código e testes.

# 15. Estratégia de testes

O sistema deverá passar por diferentes tipos de testes.

## 15.1 Testes funcionais

Verificar se cada funcionalidade atende ao requisito correspondente.

Exemplos:

- Cadastro e login.
- Criação e edição de hábitos.
- Registro de humor.
- Cadastro de receitas e despesas.
- Criação de compromissos.
- Cadastro de medicamentos.
- Gerenciamento de usuários pelo administrador.

## 15.2 Testes de integração

Verificar a comunicação entre:

- Front-end e back-end.
- Back-end e banco de dados.
- Sistema de autenticação e rotas protegidas.
- Sistema de notificações e módulos correspondentes.

## 15.3 Testes de usabilidade

Verificar:

- Facilidade de navegação.
- Clareza das informações.
- Organização das telas.
- Facilidade de utilização em dispositivos móveis.

## 15.4 Testes de segurança

Verificar:

- Proteção de contas.
- Controle de permissões.
- Isolamento dos dados dos usuários.
- Proteção das rotas administrativas.
- Validação de dados recebidos.

## 15.5 Testes de responsividade

Verificar o funcionamento em:

- Computadores.
- Tablets.
- Smartphones.

# 16. Critérios gerais de aceitação

O projeto será considerado funcional quando:

- O usuário conseguir criar uma conta e realizar login.
- Os módulos permitirem executar suas operações previstas.
- Os dados forem armazenados e recuperados corretamente.
- Os usuários não conseguirem acessar informações de outras contas.
- Os relatórios apresentarem informações coerentes com os registros.
- Os lembretes funcionarem nos dispositivos compatíveis e autorizados.
- O aplicativo apresentar funcionamento adequado em dispositivos móveis.
- O painel administrativo respeitar as permissões estabelecidas.
- Os principais requisitos funcionais e não funcionais forem testados.
- A documentação técnica e do usuário estiver disponível.

# 17. Funcionalidades fora do escopo inicial

As seguintes funcionalidades não fazem parte da versão planejada atualmente:

- Sistema de XP e níveis.
- Lista de tarefas (To-do) independente.
- Funcionalidades avançadas de inteligência artificial.
- Integrações bancárias automáticas.
- Integrações externas avançadas com serviços de saúde.

Essas funcionalidades poderão ser avaliadas em versões futuras.

# 18. Considerações finais

O Vida em Dia tem como objetivo oferecer uma solução integrada para organização pessoal, reunindo ferramentas que normalmente são utilizadas em diferentes aplicativos.

A proposta é permitir que o usuário acompanhe sua rotina, hábitos, finanças, compromissos, estudos, saúde e objetivos em um único ambiente.

O desenvolvimento será realizado de maneira modular, permitindo que as funcionalidades sejam implementadas gradualmente e testadas de forma independente.

Com uma equipe de três integrantes e previsão de conclusão em outubro de 2027, o projeto será desenvolvido por etapas, priorizando inicialmente as funcionalidades essenciais e posteriormente os módulos complementares.

O resultado esperado é uma aplicação funcional, responsiva, segura e de fácil utilização, capaz de auxiliar os usuários na organização e no acompanhamento de diferentes áreas de suas vidas.

---

**Documento:** Especificação de Requisitos e Documentação Geral  
**Projeto:** Vida em Dia  
**Versão:** 1.0
