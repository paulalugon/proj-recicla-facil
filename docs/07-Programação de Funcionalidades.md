# Programação de Funcionalidades

Este documento detalha a implementação de cada requisito funcional do sistema **Recicla Fácil**, relacionando-os com os artefatos desenvolvidos e os responsáveis por cada funcionalidade.

## Implementação dos Requisitos Funcionais

### RF-01: Cadastro de Usuários

**Descrição:** O sistema deve permitir o cadastro de usuários (Pessoa Física, Pessoa Jurídica e ONG).

**Prioridade:** ALTA

**Artefatos Produzidos:**
- `Controllers/AuthController.cs` - método `Register()` e `Register(User user, Address address)`
- `Views/Auth/Register.cshtml` - formulário de cadastro
- `Models/User.cs` - modelo de dados do usuário
- `Models/Address.cs` - modelo de dados do endereço
- `Models/Organization.cs` - modelo de dados da organização

**Implementação Detalhada:**

O cadastro é realizado através do `AuthController` que processa os dados do formulário. O método valida:
- Campos obrigatórios (nome, email, senha, documento)
- Duplicidade de email e documento
- Tipo de usuário (PF, PJ ou ONG)

Após validação, o sistema:
1. Cria o registro do endereço no banco de dados
2. Cria o usuário vinculado ao endereço
3. Se o tipo for ONG, cria automaticamente uma organização vinculada
4. Inicializa pontos do usuário com 0
5. Registra timestamps de criação e atualização

**Aluno(a) Responsável:** Paula Alves de Souza Lugon

---

### RF-02: Login e Logout

**Descrição:** O sistema deve permitir que o usuário faça login e logout.

**Prioridade:** ALTA

**Artefatos Produzidos:**
- `Controllers/AuthController.cs` - métodos `Login()`, `Login(string email, string password)` e `Logout()`
- `Views/Auth/Login.cshtml` - formulário de login
- `Views/Shared/_Layout.cshtml` - botão de logout na navbar

**Implementação Detalhada:**

O login utiliza autenticação por email e senha com gerenciamento de sessão:

**Login:**
1. Valida campos obrigatórios
2. Busca usuário por email e senha no banco de dados
3. Cria sessão com: UserId, UserName e UserType
4. Redireciona para página inicial
5. Registra log de acesso

**Logout:**
1. Limpa todos os dados da sessão
2. Redireciona para página inicial

**Aluno(a) Responsável:** Paula Alves de Souza Lugon

---

### RF-03: Visualização e Localização de Pontos de Coleta

**Descrição:** O sistema deve permitir que o usuário visualize e localize pontos de coleta próximos, em lista ordenada e com filtros.

**Prioridade:** ALTA

**Artefatos Produzidos:**
- `Controllers/StationController.cs` - método `Index(string? city, int? materialId)`
- `Views/Station/Index.cshtml` - lista de pontos com filtros
- `Models/RecyclingStation.cs` - modelo de ponto de coleta
- `Models/RecyclingStationMaterial.cs` - relação entre ponto e material

**Implementação Detalhada:**

A listagem de pontos de coleta possui funcionalidades de busca e filtro:

**Funcionalidades:**
1. Lista todos os pontos de coleta ordenados por nome
2. Filtro por cidade (busca parcial)
3. Filtro por tipo de material aceito
4. Exibe informações: nome, endereço, organização responsável e materiais aceitos
5. Inclui relacionamentos com: Address, Organization e Materials


**Aluno(a) Responsável:** Marco Antonio Mosso

---

### RF-04: Visualização de Instruções de Pontos de Coleta

**Descrição:** O sistema deve permitir que o usuário visualize instruções específicas de cada ponto de coleta.

**Prioridade:** BAIXA

**Artefatos Produzidos:**
- `Controllers/StationController.cs` - método `Details(int id)`
- `Views/Station/Details.cshtml` - detalhes do ponto de coleta

**Implementação Detalhada:**

A página de detalhes exibe informações completas do ponto:

**Informações Exibidas:**
1. Nome do ponto de coleta
2. Endereço completo
3. Telefone de contato
4. Organização responsável
5. Materiais aceitos e pontos por kg
6. Instruções específicas de descarte
7. Horário de funcionamento (quando disponível)


**Aluno(a) Responsável:** Marco Antonio Mosso

---

### RF-05: Registro de Coleta

**Descrição:** O sistema deve permitir que o usuário registre uma coleta (materiais, tipos, peso, etc.).

**Prioridade:** ALTA

**Artefatos Produzidos:**
- `Controllers/CollectionController.cs` - métodos `Create(int stationId)` e `Create(...)`
- `Views/Collection/Create.cshtml` - formulário de registro de coleta
- `Models/GarbageCollection.cs` - modelo de coleta
- `Models/GarbageCollectionMaterial.cs` - materiais da coleta

**Implementação Detalhada:**

O registro de coleta permite que usuários informem entregas de materiais:

**Processo:**
1. Usuário seleciona o ponto de coleta
2. Informa data da coleta
3. Seleciona materiais e respectivos pesos
4. Adiciona observações (opcional)
5. Sistema calcula pontos baseado em: peso × pontos por kg do material
6. Coleta criada com status "PENDING" aguardando confirmação da ONG


**Aluno(a) Responsável:** Igor Franklin Cardoso Almeida

---

### RF-06: Histórico de Coletas

**Descrição:** O sistema deve permitir que o usuário consulte um histórico detalhado de coletas.

**Prioridade:** ALTA

**Artefatos Produzidos:**
- `Controllers/CollectionController.cs` - métodos `MyCollections()` e `Details(int id)`
- `Views/Collection/MyCollections.cshtml` - lista de coletas do usuário
- `Views/Collection/Details.cshtml` - detalhes da coleta

**Implementação Detalhada:**

O histórico apresenta todas as coletas do usuário:

**Funcionalidades:**
1. Lista ordenada por data (mais recentes primeiro)
2. Filtro automático por usuário logado ou organização (se ONG)
3. Exibe: data, ponto de coleta, status, pontos e materiais
4. Link para detalhes completos de cada coleta
5. Indicadores visuais de status (pendente, confirmado, rejeitado)

**Aluno(a) Responsável:** Igor Franklin Cardoso Almeida

---

### RF-07: Gerenciamento de Pontos de Coleta (ONG)

**Descrição:** O sistema deve permitir que o funcionário da ONG gerencie as informações sobre pontos de coleta.

**Prioridade:** ALTA

**Artefatos Produzidos:**
- `Controllers/StationController.cs` - métodos `Create()`, `Edit(int id)` e métodos POST correspondentes
- `Views/Station/Create.cshtml` - formulário de criação de ponto
- `Views/Station/Edit.cshtml` - formulário de edição de ponto
- `Views/Station/EditOrganization.cshtml` - edição de descrição da organização

**Implementação Detalhada:**

ONGs podem criar e gerenciar seus pontos de coleta:

**Funcionalidades de Criação:**
1. Informar nome, telefone e instruções do ponto
2. Adicionar endereço completo
3. Selecionar materiais aceitos
4. Definir pontos por kg para cada material
5. Vinculação automática à organização da ONG

**Funcionalidades de Edição:**
1. Atualizar informações do ponto
2. Modificar endereço
3. Adicionar/remover materiais aceitos
4. Atualizar instruções
5. Alterar pontuação por material


**Aluno(a) Responsável:** Marco Antonio Mosso

---

### RF-08: Gerenciamento de Registros de Entrega (ONG)

**Descrição:** O sistema deve permitir o funcionário da ONG visualizar, confirmar e rejeitar registros de entrega feitos pelos usuários.

**Prioridade:** MÉDIA

**Artefatos Produzidos:**
- `Controllers/AdminController.cs` - métodos `PendingCollections()`, `ConfirmCollection(int id, string? confirmationNote)` e `RejectCollection(int id, string? confirmationNote)`
- `Views/Admin/PendingCollections.cshtml` - lista de coletas pendentes

**Implementação Detalhada:**

ONGs podem gerenciar as entregas registradas:

**Funcionalidades:**
1. Visualizar todas as coletas pendentes dos pontos da organização
2. Ver detalhes: usuário, data, materiais, pesos e pontos
3. Confirmar coleta com nota opcional
4. Rejeitar coleta com justificativa
5. Ao confirmar, pontos são creditados automaticamente ao usuário


**Aluno(a) Responsável:** Juliana de Lima Oliveira

---

### RF-09: Cálculo e Atribuição de Pontos

**Descrição:** O sistema deve calcular e atribuir pontos ao usuário com base na confirmação da ONG.

**Prioridade:** ALTA

**Artefatos Produzidos:**
- `Controllers/CollectionController.cs` - cálculo de pontos no método Create
- `Controllers/AdminController.cs` - atribuição de pontos no método ConfirmCollection
- `Models/User.cs` - campo Points
- `Models/GarbageCollection.cs` - campo Points

**Implementação Detalhada:**

O sistema de pontos funciona em duas etapas:

**Etapa 1 - Cálculo (Registro da Coleta):**
1. Para cada material informado: pontos = peso (kg) × pontos por kg
2. Soma total de pontos é armazenada na coleta
3. Pontos ficam "reservados" com status PENDING

**Etapa 2 - Atribuição (Confirmação da ONG):**
1. ONG confirma a coleta
2. Pontos são transferidos para o usuário
3. Campo User.Points é incrementado
4. Histórico de pontuação é mantido


**Aluno(a) Responsável:** Alice de Freitas Ferreira

---

### RF-10: Ranking de Usuários

**Descrição:** O sistema deve exibir um ranking geral de usuários.

**Prioridade:** MÉDIA

**Artefatos Produzidos:**
- `Controllers/AdminController.cs` - método `Ranking()`
- `Views/Admin/Ranking.cshtml` - exibição do ranking

**Implementação Detalhada:**

O ranking apresenta os usuários ordenados por pontos:

**Funcionalidades:**
1. Lista top 100 usuários
2. Ordenação por pontos (maior para menor)
3. Exibe posição, nome, tipo de usuário e pontos
4. Destaque visual para top 3 (ouro, prata, bronze)
5. Filtra apenas usuários PF e PJ (exclui ONGs)


**Aluno(a) Responsável:** Alice de Freitas Ferreira

---

### RF-11: Painel de Controle com Estatísticas (ONG)

**Descrição:** O sistema deve fornecer um painel de controle com estatísticas para ONGs.

**Prioridade:** ALTA

**Artefatos Produzidos:**
- `Controllers/AdminController.cs` - método `Index()`
- `Views/Admin/Index.cshtml` - dashboard com estatísticas

**Implementação Detalhada:**

Dashboard completo para gestão da ONG:

**Estatísticas Exibidas:**
1. **Pontos de Coleta:** total de pontos cadastrados pela organização
2. **Coletas Pendentes:** aguardando confirmação
3. **Coletas Confirmadas:** total de coletas aprovadas
4. **Peso Total Coletado:** soma de todos os materiais confirmados (em kg)


**Aluno(a) Responsável:** Juliana de Lima Oliveira

---

### RF-12: Conteúdo Educativo sobre Reciclagem

**Descrição:** O sistema deve disponibilizar conteúdo educativo sobre reciclagem.

**Prioridade:** BAIXA

**Artefatos Produzidos:**
- `Views/Home/Index.cshtml` - seção com informações educativas
- Conteúdo estático na página inicial

**Implementação Detalhada:**

Conteúdo educativo apresentado na página inicial:

**Tópicos Abordados:**
1. Importância da reciclagem
2. Tipos de materiais recicláveis
3. Como separar corretamente o lixo
4. Impacto ambiental da reciclagem
5. Benefícios para a comunidade

**Formato:**
- Seções com cards informativos
- Ícones representativos para cada tipo de material
- Linguagem acessível e didática
- Design responsivo e atrativo

**Aluno(a) Responsável:** Mikaella Luiza Crisostomo Souza

---

### RF-13: Feedback sobre Coletas e Pontos de Coleta

**Descrição:** O sistema deve permitir que o usuário envie feedback sobre coletas ou pontos de coleta.

**Prioridade:** BAIXA

**Artefatos Produzidos:**
- `Models/GarbageCollectionFeedback.cs` - modelo de feedback
- Estrutura de banco de dados preparada para feedback

**Implementação Detalhada:**

Sistema de feedback preparado para implementação futura:

**Estrutura Planejada:**
1. Modelo de dados criado com campos: Id, GarbageCollectionId, UserId, Rating, Comment, CreatedAt
2. Relacionamento com GarbageCollection e User
3. Suporte para avaliação com estrelas (1-5)
4. Comentário textual opcional

**Status:** Estrutura criada, aguardando implementação de controllers e views.

**Aluno(a) Responsável:** Mikaella Luiza Crisostomo Souza

---

### RF-14: Visualização e Resposta de Feedbacks (ONG)

**Descrição:** O sistema deve permitir o funcionário da ONG visualizar e responder feedbacks.

**Prioridade:** BAIXA

**Artefatos Produzidos:**
- `Models/GarbageCollectionFeedback.cs` - campo Response para resposta da ONG

**Implementação Detalhada:**

Sistema de resposta a feedbacks preparado:

**Funcionalidades Planejadas:**
1. Lista de feedbacks recebidos
2. Filtro por ponto de coleta
3. Campo para resposta da ONG
4. Notificação ao usuário quando respondido

**Status:** Estrutura criada, aguardando implementação de controllers e views.

**Aluno(a) Responsável:** Mikaella Luiza Crisostomo Souza

---

## Tabela Resumo de Implementação

| ID     | Descrição do Requisito                                      | Artefatos Principais                                                                | Aluno(a) Responsável            |
| ------ | ----------------------------------------------------------- | ----------------------------------------------------------------------------------- | ------------------------------- |
| RF-001 | Cadastro de usuários (PF, PJ, ONG)                          | AuthController.cs, Register.cshtml, User.cs, Address.cs, Organization.cs            | Paula Alves de Souza Lugon      |
| RF-002 | Login e logout de usuários                                  | AuthController.cs (Login, Logout), Login.cshtml, _Layout.cshtml                     | Paula Alves de Souza Lugon      |
| RF-003 | Visualizar e localizar pontos de coleta com filtros         | StationController.cs (Index), Index.cshtml, RecyclingStation.cs                     | Marco Antonio Mosso             |
| RF-004 | Visualizar instruções específicas de ponto de coleta        | StationController.cs (Details), Details.cshtml                                      | Marco Antonio Mosso             |
| RF-005 | Registrar coleta (materiais, tipos, peso)                   | CollectionController.cs (Create), Create.cshtml, GarbageCollection.cs               | Igor Franklin Cardoso Almeida   |
| RF-006 | Consultar histórico detalhado de coletas                    | CollectionController.cs (MyCollections, Details), MyCollections.cshtml              | Igor Franklin Cardoso Almeida   |
| RF-007 | Gerenciar informações de pontos de coleta (ONG)             | StationController.cs (Create, Edit), Create.cshtml, Edit.cshtml                     | Marco Antonio Mosso             |
| RF-008 | Visualizar, confirmar e rejeitar registros de entrega (ONG) | AdminController.cs (PendingCollections, Confirm, Reject), PendingCollections.cshtml | Juliana de Lima Oliveira        |
| RF-009 | Calcular e atribuir pontos com base na confirmação da ONG   | CollectionController.cs, AdminController.cs, User.cs, GarbageCollection.cs          | Alice de Freitas Ferreira       |
| RF-010 | Exibir ranking geral de usuários                            | AdminController.cs (Ranking), Ranking.cshtml                                        | Alice de Freitas Ferreira       |
| RF-011 | Painel de controle com estatísticas para ONGs               | AdminController.cs (Index), Index.cshtml                                            | Juliana de Lima Oliveira        |
| RF-012 | Disponibilizar conteúdo educativo sobre reciclagem          | Home/Index.cshtml                                                                   | Mikaella Luiza Crisostomo Souza |
| RF-013 | Permitir envio de feedback sobre coletas/pontos             | GarbageCollectionFeedback.cs                                                        | Mikaella Luiza Crisostomo Souza |
| RF-014 | Visualizar e responder feedbacks (ONG)                      | GarbageCollectionFeedback.cs                                                        | Mikaella Luiza Crisostomo Souza |
