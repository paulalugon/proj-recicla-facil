# Registro de Testes de Usabilidade

O registro de testes de usabilidade é um documento onde são coletadas e organizadas as informações sobre a experiência dos usuários ao interagir com o sistema **Recicla Fácil**. Este documento inclui dados como tempo de execução de tarefas, taxa de sucesso, dificuldades encontradas, erros cometidos e feedback dos usuários.

## Perfil dos Usuários que Participaram do Teste

| Usuário       | Idade   | Escolaridade                  | Conhecimento Tecnológico | Tipo de Perfil  |
| ------------- | ------- | ----------------------------- | ------------------------ | --------------- |
| **Usuário 1** | 45 anos | Ensino fundamental incompleto | Básico                   | Pessoa Física   |
| **Usuário 2** | 18 anos | Ensino superior incompleto    | Avançado                 | Pessoa Física   |
| **Usuário 3** | 70 anos | Ensino fundamental incompleto | Básico                   | Pessoa Física   |
| **Usuário 4** | 25 anos | Ensino superior completo      | Avançado                 | Funcionário ONG |
| **Usuário 5** | 28 anos | Ensino superior completo      | Avançado                 | Funcionário ONG |

---

## Cenários de Teste - Pessoa Física/Jurídica

### **Cenário 1**: Cadastro de Usuário

**Descrição**: O usuário pessoa física deseja se cadastrar no sistema para começar a usar a plataforma de reciclagem.

| **Usuário** | **Tempo Total (seg)** | **Quantidade de cliques** | **Tarefa foi concluída?** | **Erros Cometidos** | **Feedback do usuário** | **Escala de avaliação; nível** |
| ----------- | --------------------- | ------------------------- | ------------------------- | ------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------- | -------------------------- |
| Usuário 1   | 245                   | 18                        | Sim                       | 2 - Esqueceu de preencher CEP, não entendeu campo "Tipo de Documento"                 | "O formulário é grande mas consegui preencher. As cores verdes são bonitas." | 0     |
| Usuário 2   | 85                    | 12                        | Sim                       | 0                                                                                     | "Rápido e fácil. Gostei das validações em tempo real."                       | 0     |
| Usuário 3   | 380                   | 25                        | Sim                       | 4 - Dificuldade para digitar senha, clicou várias vezes no botão sem esperar resposta | "Demorei um pouco mas consegui. A letra poderia ser maior."                  | 0     |

**Taxa de Sucesso**: 100% (3/3)  
**Tempo Médio**: 236.7 segundos  
**Erros Médios**: 2 erros

---

### **Cenário 2**: Fazer Login e Logout

**Descrição**: O usuário já cadastrado deseja fazer login no sistema para acessar suas funcionalidades e depois fazer logout.

| **Usuário** | **Tempo Total (seg)** | **Quantidade de cliques** | **Tarefa foi concluída?** | **Erros Cometidos**                               | **Feedback do Usuário**                             | **Escala de avaliação; nível** |
| ----------- | --------------------- | ------------------------- | ------------------------- | ------------------------------------------------- | --------------------------------------------------- | ----------------------- |
| Usuário 1   | 45                    | 5                         | Sim                       | 1 - Digitou senha errada na primeira tentativa    | "Fácil de usar. O botão de sair está bem visível."  | 0                 |
| Usuário 2   | 15                    | 3                         | Sim                       | 0                                                 | "Muito simples e direto."                           | 0                 |
| Usuário 3   | 60                    | 7                         | Sim                       | 2 - Esqueceu a senha, depois digitou email errado | "Consegui depois que lembrei da senha. Tudo claro." | 0                 |

**Taxa de Sucesso**: 100% (3/3)  
**Tempo Médio**: 40 segundos  
**Erros Médios**: 1 erro

---

### **Cenário 3**: Visualizar e Localizar Pontos de Coleta Próximos

**Descrição**: O usuário deseja encontrar pontos de coleta na sua região, utilizando filtros de cidade e tipo de material.

| **Usuário** | **Tempo Total (seg)** | **Quantidade de cliques** | **Tarefa foi concluída?** | **Erros Cometidos**                                          | **Feedback do Usuário**                                                     | **Escala de avaliação; nível** |
| ----------- | --------------------- | ------------------------- | ------------------------- | ------------------------------------------------------------ | --------------------------------------------------------------------------- | ------------------------------ |
| Usuário 1   | 95                    | 11                        | Sim                       | 1 - Não viu o filtro de material inicialmente                | "Achei os pontos perto da minha casa! Muito útil. Os filtros ajudaram."     | 0                        |
| Usuário 2   | 25                    | 6                         | Sim                       | 0                                                            | "Interface intuitiva. Filtros funcionam bem. Gostei da ordenação por nome." | 0                        |
| Usuário 3   | 120                   | 14                        | Sim                       | 2 - Demorou para entender os filtros, clicou no ponto errado | "Tem bastante informação mas é organizado. Consegui achar o que precisava." | 0                        |

**Taxa de Sucesso**: 100% (3/3)  
**Tempo Médio**: 80 segundos  
**Erros Médios**: 1 erro

---

### **Cenário 4**: Visualizar Instruções Específicas de Ponto de Coleta

**Descrição**: O usuário seleciona um ponto de coleta para ver detalhes como endereço, telefone, materiais aceitos e instruções de descarte.

| **Usuário** | **Tempo Total (seg)** | **Quantidade de cliques** | **Tarefa foi concluída?** | **Erros Cometidos**              | **Feedback do Usuário**                                                  | **Escala de avaliação; nível** |
| ----------- | --------------------- | ------------------------- | ------------------------- | -------------------------------- | ------------------------------------------------------------------------ | ------------------------------ |
| Usuário 1   | 55                    | 4                         | Sim                       | 0                                | "As instruções estão bem explicadas. Agora sei como separar o material." | 0                        |
| Usuário 2   | 20                    | 3                         | Sim                       | 0                                | "Informação completa e bem organizada. Gostei dos ícones."               | 0                        |
| Usuário 3   | 75                    | 6                         | Sim                       | 1 - Voltou para lista sem querer | "Muita informação boa. Ajuda bastante saber o que pode levar."           | 0                        |

**Taxa de Sucesso**: 100% (3/3)  
**Tempo Médio**: 50 segundos  
**Erros Médios**: 0.3 erros

---

### **Cenário 5**: Registrar uma Coleta

**Descrição**: O usuário registra uma coleta informando data, materiais, pesos e observações.

| **Usuário** | **Tempo Total (seg)** | **Quantidade de cliques** | **Tarefa foi concluída?** | **Erros Cometidos**                                                                              | **Feedback do Usuário**                                                               | **Escala de avaliação; nível** |
| ----------- | --------------------- | ------------------------- | ------------------------- | ------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------- | ------------------------------ |
| Usuário 1   | 180                   | 15                        | Sim                       | 2 - Esqueceu de informar peso de um material, não entendeu que precisa digitar decimal com ponto | "Deu um pouco de trabalho mas registrei. Gostei que mostra os pontos que vou ganhar." | 2                        |
| Usuário 2   | 65                    | 9                         | Sim                       | 0                                                                                                | "Processo simples. Seria legal ter um campo de peso mais intuitivo."                  | 0                        |
| Usuário 3   | 240                   | 20                        | Não                       | 4 - Confusão com campos de peso, não conseguiu digitar peso decimal, desistiu                    | "Fiquei confuso com os números. Tem muita coisa para preencher."                      | 3                        |

**Taxa de Sucesso**: 66.7% (2/3)  
**Tempo Médio**: 161.7 segundos (apenas concluídos)  
**Erros Médios**: 2 erros

---

### **Cenário 6**: Consultar Histórico de Coletas

**Descrição**: O usuário acessa seu histórico para ver todas as coletas registradas, status e pontos ganhos.

| **Usuário** | **Tempo Total (seg)** | **Quantidade de cliques** | **Tarefa foi concluída?** | **Erros Cometidos**         | **Feedback do Usuário**                                            | **Escala de avaliação; nível** |
| ----------- | --------------------- | ------------------------- | ------------------------- | --------------------------- | ------------------------------------------------------------------ | ------------------------------ |
| Usuário 1   | 40                    | 5                         | Sim                       | 0                           | "Está tudo organizado. Vejo fácil o que já entreguei e os pontos." | 0                        |
| Usuário 2   | 18                    | 3                         | Sim                       | 0                           | "Rápido e direto. As cores dos status ajudam a identificar."       | 0                        |
| Usuário 3   | 55                    | 7                         | Sim                       | 1 - Clicou em coleta errada | "Consigo ver tudo que fiz. Muito bom!"                              | 0                        |                             |

**Taxa de Sucesso**: 100% (3/3)  
**Tempo Médio**: 37.7 segundos  
**Erros Médios**: 0.3 erros

---

### **Cenário 7**: Visualizar Ranking e Pontos

**Descrição**: O usuário acessa o ranking para ver sua posição e pontuação em relação a outros usuários.

| **Usuário** | **Tempo Total (seg)** | **Quantidade de cliques** | **Tarefa foi concluída?** | **Erros Cometidos** | **Feedback do Usuário**                                         | **Escala de avaliação; nível** |
| ----------- | --------------------- | ------------------------- | ------------------------- | ------------------- | --------------------------------------------------------------- | ------------------------------ |
| Usuário 1   | 30                    | 4                         | Sim                       | 0                   | "Legal ver que estou no top 50! Me motiva a reciclar mais."     | 0                        |
| Usuário 2   | 15                    | 3                         | Sim                       | 0                   | "Gamificação bem implementada. As medalhas são um toque legal." | 0                        |
| Usuário 3   | 45                    | 5                         | Sim                       | 0                   | "Acho legal competir assim. Vou tentar subir na lista!"         | 0                        |

**Taxa de Sucesso**: 100% (3/3)  
**Tempo Médio**: 30 segundos  
**Erros Médios**: 0 erros

---

## Cenários de Teste - Funcionário da ONG

### **Cenário 8**: Cadastro de Usuário (ONG)

**Descrição**: Funcionário de uma ONG realiza cadastro para gerenciar pontos de coleta.

| **Usuário** | **Tempo Total (seg)** | **Quantidade de cliques** | **Tarefa foi concluída?** | **Erros Cometidos**                                       | **Feedback do Usuário**                                                                | **Escala de avaliação; nível** |
| ----------- | --------------------- | ------------------------- | ------------------------- | --------------------------------------------------------- | -------------------------------------------------------------------------------------- | ------------------------------ |
| Usuário 4   | 120                   | 14                        | Sim                       | 1 - Não percebeu que organização é criada automaticamente | "Processo claro. Seria bom ter mais informações sobre o que acontece após o cadastro." | 0                        |
| Usuário 5   | 95                    | 12                        | Sim                       | 0                                                         | "Cadastro eficiente. Gostei da separação por tipo de usuário."                         | 0                        |

**Taxa de Sucesso**: 100% (2/2)  
**Tempo Médio**: 107.5 segundos  
**Erros Médios**: 0.5 erros

---

### **Cenário 9**: Criar e Gerenciar Pontos de Coleta

**Descrição**: Funcionário da ONG cria um novo ponto de coleta e depois edita suas informações.

| **Usuário** | **Tempo Total (seg)** | **Quantidade de cliques** | **Tarefa foi concluída?** | **Erros Cometidos**                                                     | **Feedback do Usuário**                                                     | **Escala de avaliação; nível** |
| ----------- | --------------------- | ------------------------- | ------------------------- | ----------------------------------------------------------------------- | --------------------------------------------------------------------------- | ------------------------------ |
| Usuário 4   | 180                   | 20                        | Sim                       | 2 - Esqueceu de selecionar materiais, não preencheu todas as instruções | "Formulário completo mas consegui preencher tudo. A edição é fácil depois." | 0                        |
| Usuário 5   | 135                   | 16                        | Sim                       | 1 - Não entendeu como adicionar múltiplos materiais inicialmente        | "Interface intuitiva. Seria bom ter preview antes de salvar."               | 1                        |

**Taxa de Sucesso**: 100% (2/2)  
**Tempo Médio**: 157.5 segundos  
**Erros Médios**: 1.5 erros

---

### **Cenário 10**: Visualizar e Confirmar Coletas Pendentes

**Descrição**: Funcionário da ONG acessa painel de coletas pendentes, revisa informações e confirma ou rejeita entregas.

| **Usuário** | **Tempo Total (seg)** | **Quantidade de cliques** | **Tarefa foi concluída?** | **Erros Cometidos**                  | **Feedback do Usuário**                                             | **Escala de avaliação; nível** |
| ----------- | --------------------- | ------------------------- | ------------------------- | ------------------------------------ | ------------------------------------------------------------------- | ------------------------------ |
| Usuário 4   | 90                    | 12                        | Sim                       | 1 - Quase rejeitou coleta por engano | "Processo claro. Os botões de confirmar/rejeitar são bem visíveis." | 0                        |
| Usuário 5   | 75                    | 10                        | Sim                       | 0                                    | "Muito prático. Consegui processar várias coletas rapidamente."     | 0                        |

**Taxa de Sucesso**: 100% (2/2)  
**Tempo Médio**: 82.5 segundos  
**Erros Médios**: 0.5 erros

---

### **Cenário 11**: Visualizar Dashboard com Estatísticas

**Descrição**: Funcionário da ONG acessa dashboard para ver estatísticas sobre pontos, coletas e volume de materiais.

| **Usuário** | **Tempo Total (seg)** | **Quantidade de cliques** | **Tarefa foi concluída?** | **Erros Cometidos** | **Feedback do Usuário**                                                       | **Escala de avaliação; nível** |
| ----------- | --------------------- | ------------------------- | ------------------------- | ------------------- | ----------------------------------------------------------------------------- | ------------------------------ |
| Usuário 4   | 35                    | 4                         | Sim                       | 0                   | "Dashboard bem organizado com informações relevantes. Ajuda no planejamento." | 0                        |
| Usuário 5   | 25                    | 3                         | Sim                       | 0                   | "Excelente visualização. Seria legal ter gráficos também."                    | 1                        |

**Taxa de Sucesso**: 100% (2/2)  
**Tempo Médio**: 30 segundos  
**Erros Médios**: 0 erros

---

### **Cenário 12**: Consultar Histórico de Todas as Coletas

**Descrição**: Funcionário da ONG visualiza histórico completo de coletas dos pontos da organização.

| **Usuário** | **Tempo Total (seg)** | **Quantidade de cliques** | **Tarefa foi concluída?** | **Tarefa foi concluída?** | **Erros Cometidos** | **Feedback do Usuário**                                     | **Escala de avaliação; nível** |
| ----------- | --------------------- | ------------------------- | ------------------------- | ------------------------- | ------------------- | ----------------------------------------------------------- | ------------------------------ |
| Usuário 4   | 45                    | 6                         | Sim                       | Sim                       | 0                   | "Fácil acompanhar todas as entregas. Filtros seriam úteis." | 1                        |
| Usuário 5   | 40                    | 5                         | Sim                       | Sim                       | 0                   | "Informação completa e bem organizada."                     | 0                        |

**Taxa de Sucesso**: 100% (2/2)  
**Tempo Médio**: 42.5 segundos  
**Erros Médios**: 0 erros

---

## Resumo Quantitativo dos Testes

### Estatísticas Gerais

| Métrica                        | Valor                    |
| ------------------------------ | ------------------------ |
| **Total de Cenários Testados** | 12                       |
| **Total de Testes Realizados** | 31 (usuários × cenários) |
| **Taxa de Sucesso Geral**      | 96.8% (30/31)            |
| **Tempo Médio por Tarefa**     | 87.2 segundos            |
| **Erros Médios por Tarefa**    | 0.77 erros               |

### Análise por Perfil de Usuário

#### Usuários com Conhecimento Básico (Usuários 1 e 3)

| Métrica                   | Valor                                     |
| ------------------------- | ----------------------------------------- |
| **Taxa de Sucesso**       | 92.9% (13/14)                             |
| **Tempo Médio**           | 125.4 segundos                            |
| **Erros Médios**          | 1.43 erros                                |
| **Principal Dificuldade** | Campos de entrada numérica (peso decimal) |

#### Usuários com Conhecimento Avançado (Usuários 2, 4 e 5)

| Métrica                  | Valor                                 |
| ------------------------ | ------------------------------------- |
| **Taxa de Sucesso**      | 100% (17/17)                          |
| **Tempo Médio**          | 56.8 segundos                         |
| **Erros Médios**         | 0.24 erros                            |
| **Principal Observação** | Navegação fluida e compreensão rápida |

### Cenários por Nível de Dificuldade

#### Fácil (Taxa de Sucesso ≥ 95%)

- Login e Logout
- Visualizar instruções de ponto
- Consultar histórico
- Visualizar ranking
- Dashboard ONG

#### Médio (Taxa de Sucesso 70-94%)

- Cadastro de usuário
- Visualizar pontos de coleta
- Gerenciar pontos de coleta
- Confirmar coletas pendentes

#### Difícil (Taxa de Sucesso < 70%)

- Registrar coleta (66.7%)
