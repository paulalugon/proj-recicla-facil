# Registro de Testes de Software

## Casos de Teste Executados

### CT-001.1: Cadastro de Usuário

|    **Caso de Teste**    |                                                                                         **CT-001.1 – Cadastro de Usuário (PF)**                                                                                          |
| :---------------------: | :----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                              RF-001 - O sistema deve permitir o cadastro de usuários (Pessoa Física, Pessoa Jurídica e ONG)                                                              |
|      **Objetivo**       |                                                                  Verificar se o sistema permite cadastrar novos usuários com todos os tipos disponíveis                                                                  |
|  **Passos Executados**  | **Cadastro PF:**<br>1. Acessar a tela de cadastro<br>2. Selecionar tipo de usuário (PF)<br>3. Preencher: Nome, CPF, Telefone, E-mail, Endereço completo, Senha<br>4. Aceitar termos de uso<br>5. Clicar em "Criar conta" |
|  **Dados de Entrada**   |          Nome: Teste PF<br>CPF: 123.456.789-00<br>Email: testepf@teste.com<br>Telefone:(11)98765-4321<br>Endereço: Praça da Sé, 100, Edifício Central, Sé, São Paulo, SP, 01001-000<br>Senha: testepf@teste.com          |
|   **Vídeos do Teste**   |           [Banco de Dados](https://drive.google.com/file/d/1dMotzaDf1r58V96Kcp9iy-s6HMjiyR3E/view?usp=sharing) [Cadastro](https://drive.google.com/file/d/1z1JXYQG-tq1v4MpHouybaHQQd_VyQNBs/view?usp=sharing)            |
| **Resultado Esperado**  |                                                                  **Cadastro Bem-sucedido:** Sistema exibe mensagem de sucesso e salva os dados no banco                                                                  |
|  **Resultado Obtido**   |                                     ✅ **Cadastro:** Sistema exibiu mensagem "Cadastro realizado com sucesso!" e redirecionou para tela de login. Dados salvos corretamente no banco.                                     |
|       **Status**        |                                                                                                       **APROVADO**                                                                                                       |
|     **Observações**     |                                                            Validações funcionando corretamente. Sistema cria cadastro automaticamente como Pessoa Física(PF).                                                            |
|     **Evidências**      |                                                                                                                                                                                                                          |

### CT-001.2: Cadastro de Usuário

|    **Caso de Teste**    |                                                                                                             **CT-001.2 – Cadastro de Usuário (PJ)**                                                                                                             |
| :---------------------: | :-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                                                 RF-001 - O sistema deve permitir o cadastro de usuários (Pessoa Física, Pessoa Jurídica e ONG)                                                                                  |
|      **Objetivo**       |                                                                                     Verificar se o sistema permite cadastrar novos usuários com todos os tipos disponíveis                                                                                      |
|  **Passos Executados**  | **Cadastro PJ:**<br>1. Acessar a tela de cadastro<br>2. Selecionar tipo de usuário (PJ)<br>3. Preencher: Nome, CNPJ, Selecionar área de atuação "Empresa", Telefone, E-mail, Endereço completo, Senha<br>4. Aceitar termos de uso<br>5. Clicar em "Criar conta" |
|  **Dados de Entrada**   |                       Nome: Teste PJ<br>CNPJ: 00.111.222/0001-33<br>Email: testepj@teste.com<br>Telefone:(21)3210-5432<br>Endereço: Avenida Rio Branco, 200, Andar 15, Centro, Rio de Janeiro, RJ, 20040-000<br>Senha: testepj@teste.com                        |
|   **Vídeos do Teste**   |                                                                     [Cadastro, Login e Banco de dados](https://drive.google.com/file/d/10iyumV2RtJDTAzPYH3Q5RfwETlO-mah0/view?usp=sharing)                                                                      |
| **Resultado Esperado**  |                                                                                     **Cadastro Bem-sucedido:** Sistema exibe mensagem de sucesso e salva os dados no banco                                                                                      |
|  **Resultado Obtido**   |                                                        ✅ **Cadastro:** Sistema exibiu mensagem "Cadastro realizado com sucesso!" e redirecionou para tela de login. Dados salvos corretamente no banco.                                                         |
|       **Status**        |                                                                                                                          **APROVADO**                                                                                                                           |
|     **Observações**     |                                                                              Validações funcionando corretamente. Sistema cria cadastro automaticamente como Pessoa Jurídica (PJ).                                                                              |
|     **Evidências**      |                                                                                                                                                                                                                                                                 |

### CT-001.3: Cadastro de Usuário

|    **Caso de Teste**    |                                                                                                           **CT-001.3 – Cadastro de Usuário (ONG)**                                                                                                           |
| :---------------------: | :----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                                                RF-001 - O sistema deve permitir o cadastro de usuários (Pessoa Física, Pessoa Jurídica e ONG)                                                                                |
|      **Objetivo**       |                                                                                    Verificar se o sistema permite cadastrar novos usuários com todos os tipos disponíveis                                                                                    |
|  **Passos Executados**  | **Cadastro ONG:**<br>1. Acessar a tela de cadastro<br>2. Selecionar tipo de usuário (PJ)<br>3. Preencher: Nome, CNPJ, Selecionar área de atuação "ONG", Telefone, E-mail, Endereço completo, Senha<br>4. Aceitar termos de uso<br>5. Clicar em "Criar conta" |
|  **Dados de Entrada**   |                           Nome: Teste ONG<br>CNPJ: 99.888.777/0001-66<br>Email: testeong@teste.com<br>Telefone:(31)2345-6789<br>Endereço: Rua da Paz, 50, Funcionários, Belo Horizonte, BH, 30130-100<br>Senha: testeong@teste.com                           |
|   **Vídeos do Teste**   |                                                                    [Cadastro, Login e Banco de dados](https://drive.google.com/file/d/1e9lzjDJoO5qgSTnRldDQU2P2fac_t2LQ/view?usp=sharing)                                                                    |
| **Resultado Esperado**  |                                                                                    **Cadastro Bem-sucedido:** Sistema exibe mensagem de sucesso e salva os dados no banco                                                                                    |
|  **Resultado Obtido**   |                                                       ✅ **Cadastro:** Sistema exibiu mensagem "Cadastro realizado com sucesso!" e redirecionou para tela de login. Dados salvos corretamente no banco.                                                       |
|       **Status**        |                                                                                                                         **APROVADO**                                                                                                                         |
|     **Observações**     |                                                                            Validações funcionando corretamente. Sistema cria cadastro automaticamente como Pessoa Jurídica (ONG).                                                                            |
|     **Evidências**      |                                                                                                                                                                                                                                                              |

### CT-002: Login e Logout de Usuário

|    **Caso de Teste**    |                                                                                             **CT-002 – Login e Logout de Usuário**                                                                                              |
| :---------------------: | :-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                                               RF-002 - O sistema deve permitir que o usuário faça login e logout                                                                                |
|      **Objetivo**       |                                                                                         Verificar autenticação e encerramento de sessão                                                                                         |
|  **Passos Executados**  |                                          **Login:**<br>1. Acessar tela de login<br>2. Digitar email e senha<br>3. Clicar em "Entrar"<br><br>**Logout:**<br>4. Clicar em "Sair" no menu                                          |
|  **Dados de Entrada**   | Pessoa Física: Email: testepf@teste.com<br>Senha: testepf@teste.com<br> Pessoa Jurídica: Email: testepj@teste.com<br>Senha: testepj@teste.com<br> Pessoa Jurídica (ONG): Email: testeong@teste.com<br>Senha: testeong@teste.com |
| **Resultado Esperado**  |                                   **Login:** Sistema autentica e redireciona para página inicial com menu personalizado<br>**Logout:** Sessão encerrada e redirecionamento para tela inicial                                    |
|  **Resultado Obtido**   |        ✅ **Login:** Autenticação bem-sucedida, sessão criada com UserId, UserName e UserType. Menu exibido corretamente.<br>✅ **Logout:** Sessão limpa, redirecionamento correto, menu voltou ao estado não autenticado.        |
|       **Status**        |                                                                                                          **APROVADO**                                                                                                           |
|     **Observações**     |                                                                     Sistema valida credenciais corretamente e exibe mensagem de erro para dados inválidos.                                                                      |
|     **Evidências**      |                                                                                                                                                                                                                                 |

### CT-003: Visualizar e Localizar Pontos de Coleta Próximos

|    **Caso de Teste**    |                                                          **CT-003 – Visualizar e Localizar Pontos de Coleta**                                                          |
| :---------------------: | :--------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                          RF-003 - O sistema deve permitir visualizar e localizar pontos de coleta com filtros                                          |
|      **Objetivo**       |                                                        Verificar listagem, busca e filtros de pontos de coleta                                                         |
|  **Passos Executados**  |    1. Fazer login<br>2. Acessar "Pontos de Coleta"<br>3. Visualizar lista<br>4. Escrever nome da cidade: "São Paulo"<br>5. Aplicar filtro por material: "Plástico"     |
|  **Dados de Entrada**   |                                                                Cidade: São Paulo<br>Material: Plástico                                                                 |
| **Resultado Esperado**  |                            Sistema exibe lista ordenada de pontos com nome, endereço e materiais aceitos, respeitando os filtros aplicados                             |
|  **Resultado Obtido**   | ✅ Lista exibida corretamente ordenada por nome. Filtros funcionando adequadamente, retornando apenas pontos da cidade especificada que aceitam o material selecionado. |
|       **Status**        |                                                                              **APROVADO**                                                                              |
|     **Observações**     |                                                    Interface responsiva e intuitiva. Filtros podem ser combinados.                                                     |
|     **Evidências**      |                   ![Evidência 1 - Criar Novo Ponto](img/ct003-evidencia-1.png)<br>![Evidência 2 - Formulário de Criação](img/ct003-evidencia-2.png)                    |

---

### CT-004: Visualizar Instruções Específicas de Ponto de Coleta

|    **Caso de Teste**    |                                                                               **CT-004 – Visualizar Instruções de Ponto**                                                                                |
| :---------------------: | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                             RF-004 - O sistema deve permitir visualizar instruções específicas de cada ponto                                                             |
|      **Objetivo**       |                                                                       Verificar exibição de detalhes completos do ponto de coleta                                                                        |
|  **Passos Executados**  |                                                         1. Acessar lista de pontos<br>2. Selecionar "EcoPonto Centro"<br>3. Visualizar detalhes                                                          |
|  **Dados de Entrada**   |                                                                                    Seleção do ponto "EcoPonto Centro"                                                                                    |
| **Resultado Esperado**  |                                               Sistema exibe nome, endereço, telefone, organização responsável, materiais aceitos e instruções específicas                                                |
|  **Resultado Obtido**   | ✅ Todas as informações exibidas corretamente: nome, endereço completo, telefone, organização (incluindo nome do responsável), lista de materiais com pontos por kg, e instruções detalhadas de descarte. |
|       **Status**        |                                                                                               **APROVADO**                                                                                               |
|     **Observações**     |                                                Botão "Registrar Coleta" aparece para usuários comuns. Botão "Editar" aparece apenas para ONG responsável.                                                |
|     **Evidências**      |                                    ![Evidência 1 - Criar Novo Ponto](img/ct004-evidencia-1.png)<br>![Evidência 2 - Formulário de Criação](img/ct004-evidencia-2.png)                                     |

---

### CT-005: Registro de Coleta pelo Usuário

|    **Caso de Teste**    |                                                                                                         **CT-005 – Registro de Coleta**                                                                                                          |
| :---------------------: | :----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                                                              RF-005 - O sistema deve permitir registrar uma coleta                                                                                               |
|      **Objetivo**       |                                                                                      Verificar registro de coleta com materiais, pesos e cálculo de pontos                                                                                       |
|  **Passos Executados**  |                         1. Acessar ponto de coleta<br>2. Clicar em "Registrar Coleta"<br>3. Selecionar data<br>4. Informar materiais: Papelão (5kg), Plástico (3kg)<br>5. Adicionar observação<br>6. Confirmar registro                          |
|  **Dados de Entrada**   |                                                                           Data: 15/10/2025<br>Papelão: 5kg<br>Plástico: 3kg<br>Observação: "Material limpo e separado"                                                                           |
| **Resultado Esperado**  |                                                                      Sistema registra coleta com status PENDING, calcula pontos (80 pontos) e exibe mensagem de confirmação                                                                      |
|  **Resultado Obtido**   | ✅ Coleta registrada com sucesso. Status PENDING atribuído. Pontos calculados corretamente: Papelão (5kg × 10pts = 50pts) + Plástico (3kg × 10pts = 30pts) = 80pts. Mensagem "Coleta registrada com sucesso! Aguarde confirmação da ONG" exibida. |
|       **Status**        |                                                                                                                   **APROVADO**                                                                                                                   |
|     **Observações**     |                                                                        Cálculo de pontos correto. Sistema valida que pelo menos um material com peso > 0 seja informado.                                                                         |
|     **Evidências**      |                                   ![Evidência 1 - Botão de registro de testes][(img/ct05-06/ct-05 (1))](https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-projeto-int-t4-ads-2025-2-recicla-facil/blob/registroTestes0506/docs/img/ct05-06/ct-05%20(1).png)<br>![Evidência 2 - Registro da coleta][(img/ct05-06/ct-05 (2))](https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-projeto-int-t4-ads-2025-2-recicla-facil/blob/registroTestes0506/docs/img/ct05-06/ct-05%20(2).png)<br>![Evidência 3 - Coleta registrada][(img/ct05-06/ct-05 (3))](https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-projeto-int-t4-ads-2025-2-recicla-facil/blob/registroTestes0506/docs/img/ct05-06/ct-05%20(3).png)<br>![Evidência 4 - Pontos por coleta][(img/ct05-06/ct-05 (4))](https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-projeto-int-t4-ads-2025-2-recicla-facil/blob/registroTestes0506/docs/img/ct05-06/ct-05%20(4).png)

---

### CT-006: Consulta de Histórico Detalhado de Coletas

|    **Caso de Teste**    |                                                                                                               **CT-006 – Histórico de Coletas**                                                                                                                |
| :---------------------: | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                                                                RF-006 - O sistema deve permitir consultar histórico de coletas                                                                                                 |
|      **Objetivo**       |                                                                                              Verificar listagem e visualização de detalhes de coletas do usuário                                                                                               |
|  **Passos Executados**  |                                                      1. Fazer login como usuário com coletas<br>2. Acessar "Minhas Coletas"<br>3. Visualizar lista<br>4. Selecionar uma coleta<br>5. Visualizar detalhes                                                       |
|  **Dados de Entrada**   |                                                                                                            Usuário logado com histórico de coletas                                                                                                             |
| **Resultado Esperado**  |                                                                Sistema exibe lista ordenada por data (mais recente primeiro) e permite ver detalhes incluindo materiais, pesos, local e status                                                                 |
|  **Resultado Obtido**   | ✅ Lista exibida corretamente em ordem decrescente de data. Detalhes completos disponíveis: data, ponto de coleta, endereço, materiais com pesos, pontos calculados, status (PENDING/CONFIRMED/REJECTED), e data/responsável pela confirmação quando aplicável. |
|       **Status**        |                                                                                                                          **APROVADO**                                                                                                                          |
|     **Observações**     |                                                                        Badges coloridos facilitam identificação de status. Para ONGs, exibe coletas de todos os pontos da organização.                                                                         |
|     **Evidências**      |                                                      ![Evidência 1 - Botão de historico](img/ct05-06/ct-06 (1))<br>![Evidência 2 - Historico de coletas](img/ct05-06/ct-06 (2))                                                                                                                                                                                           |

---

### CT-007: Gerenciar Informações de Pontos de Coleta (ONG)

|    **Caso de Teste**    |                                                                                                                                                   **CT-007 – Gerenciar Pontos de Coleta (ONG)**                                                                                                                                                   |
| :---------------------: | :-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                                                                                                         RF-007 - Funcionário da ONG deve poder gerenciar pontos de coleta                                                                                                                                         |
|      **Objetivo**       |                                                                                                                                              Verificar criação e edição de pontos de coleta pela ONG                                                                                                                                              |
|  **Passos Executados**  |                                                  **Criar:**<br>1. Login como ONG<br>2. Acessar "Pontos de Coleta"<br>3. Clicar "Novo Ponto"<br>4. Preencher dados<br>5. Confirmar<br><br>**Editar:**<br>6. Selecionar ponto criado<br>7. Clicar "Editar"<br>8. Alterar algum campo<br>9. Salvar                                                   |
|  **Dados de Entrada**   |                                                                                  **Criar:**<br>Nome: EcoPonto Teste<br>Telefone: (11) 98765-4321<br>Endereço: Av. Teste, 200<br>Materiais: Plástico, Papel<br><br>**Editar:**<br>Instruções: "Horário: 08h-19h"                                                                                   |
| **Resultado Esperado**  |                                                                                                               **Criar:** Ponto criado e vinculado à organização<br>**Editar:** Informações atualizadas com mensagem de confirmação                                                                                                                |
|  **Resultado Obtido**   |                                         ✅ **Criar:** Ponto criado com sucesso, vinculado automaticamente à organização da ONG, materiais associados com pontuação padrão de 10pts/kg.<br>✅ **Editar:** Informações atualizadas corretamente, mensagem "Ponto de coleta atualizado com sucesso!" exibida.                                          |
|       **Status**        |                                                                                                                                                                   **APROVADO**                                                                                                                                                                    |
|     **Observações**     |                                                                                                            Sistema valida que apenas a ONG proprietária pode editar seus pontos. Materiais podem ser adicionados/removidos na edição.                                                                                                             |
|     **Evidências**      | ![Evidência 1 - Criar Novo Ponto](img/ct007-evidencia-1.png)<br>![Evidência 2 - Formulário de Criação](img/ct007-evidencia-2.png)<br>![Evidência 3 - Editar Ponto](img/ct007-evidencia-3.png)<br>![Evidência 4 - Confirmação de Atualização](img/ct007-evidencia-4.png)<br>![Evidência 5 - Confirmação de Atualização](img/ct007-evidencia-5.png) |

---

### CT-008: Gerenciar Registros de Entrega (ONG)

|    **Caso de Teste**    |                                                                                                      **CT-008 – Gerenciar Registros de Entrega (ONG)**                                                                                                       |
| :---------------------: | :----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                                                          RF-008 - Funcionário da ONG deve visualizar, confirmar e editar registros                                                                                           |
|      **Objetivo**       |                                                                                                     Verificar confirmação e rejeição de coletas pela ONG                                                                                                     |
|  **Passos Executados**  |                                               1. Login como ONG<br>2. Acessar "Painel ONG"<br>3. Ver coletas pendentes<br>4. Selecionar coleta<br>5. Confirmar com nota<br>6. Testar rejeição com outra coleta                                               |
|  **Dados de Entrada**   |                                                                     **Confirmar:**<br>Nota: "Material recebido em perfeito estado"<br><br>**Rejeitar:**<br>Nota: "Material contaminado"                                                                      |
| **Resultado Esperado**  |                                                          **Confirmar:** Status muda para CONFIRMED, pontos creditados ao usuário<br>**Rejeitar:** Status muda para REJECTED, sem crédito de pontos                                                           |
|  **Resultado Obtido**   | ✅ **Confirmar:** Coleta confirmada, status atualizado para CONFIRMED, 80 pontos creditados ao usuário, data e responsável pela confirmação registrados.<br>✅ **Rejeitar:** Status atualizado para REJECTED, pontos não creditados, justificativa registrada. |
|       **Status**        |                                                                                                                         **APROVADO**                                                                                                                         |
|     **Observações**     |                                                          Sistema registra qual funcionário da ONG realizou a ação e quando. Usuário pode visualizar nota de confirmação/rejeição em seus detalhes.                                                           |
|     **Evidências**      |                                                                                                                                                                                                                                                              |

---

### CT-009: Cálculo de Pontos com Base na Confirmação da ONG

|    **Caso de Teste**    |                                                                                             **CT-009 – Cálculo de Pontos**                                                                                              |
| :---------------------: | :---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                                                    RF-009 - Sistema deve calcular e atribuir pontos                                                                                     |
|      **Objetivo**       |                                                                               Verificar cálculo correto de pontos e atribuição ao usuário                                                                               |
|  **Passos Executados**  |                 1. Usuário registra coleta (5kg papelão + 3kg plástico)<br>2. Sistema calcula pontos<br>3. ONG confirma coleta<br>4. Sistema atribui pontos ao usuário<br>5. Verificar saldo do usuário                 |
|  **Dados de Entrada**   |                                                                   Papelão: 5kg × 777pts/kg = 3885pts<br>Plástico: 3kg × 999pts/kg = 2997pts<br>Total: 6882pts                                                                   |
| **Resultado Esperado**  |                                                                     Pontos calculados no registro (80pts) e creditados ao usuário após confirmação                                                                      |
|  **Resultado Obtido**   | ✅ **Cálculo:** 80 pontos calculados corretamente na criação da coleta.<br>✅ **Atribuição:** Após confirmação da ONG, saldo do usuário aumentou de 120pts para 200pts (120 + 80). Campo UpdatedAt do usuário atualizado. |
|       **Status**        |                                                                                                      **APROVADO**                                                                                                       |
|     **Observações**     |                                                         Pontos ficam "reservados" com status PENDING até confirmação. Se rejeitado, pontos não são creditados.                                                          |
|     **Evidências**      |          ![Evidência](img/ct009-evidencia.png)                                                                                                                                                                                                               |

---

### CT-010: Exibição do Ranking Geral de Usuários

|    **Caso de Teste**    |                                                                                                                 **CT-010 – Ranking de Usuários**                                                                                                                 |
| :---------------------: | :--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                                                                            RF-010 - Sistema deve exibir ranking geral                                                                                                            |
|      **Objetivo**       |                                                                                                            Verificar ordenação e exibição do ranking                                                                                                             |
|  **Passos Executados**  |                                                                          1. Fazer login (qualquer usuário)<br>2. Acessar "Ranking"<br>3. Visualizar posições<br>4. Verificar ordenação                                                                           |
|  **Dados de Entrada**   |                                                                                                            Base de usuários com diferentes pontuações                                                                                                            |
| **Resultado Esperado**  |                                                                                          Lista top 100 usuários ordenada por pontos (maior para menor), excluindo ONGs                                                                                           |
|  **Resultado Obtido**   | ✅ Ranking exibido corretamente com top 100 usuários. Ordenação decrescente por pontos funcionando. Apenas usuários PF e PJ aparecem (ONGs excluídas). Top 3 com destaque visual especial (ouro, prata, bronze). Cada linha mostra: posição, nome, tipo e pontos. |
|       **Status**        |                                                                                                                           **APROVADO**                                                                                                                           |
|     **Observações**     |                                                                           Interface motivacional com medalhas para top 3. Sistema atualiza em tempo real quando pontos são creditados.                                                                           |
|     **Evidências**      |               ![Evidência](img/ct010-evidencia.png)                                                                                                                                                                                                                                                   |

---

### CT-011: Painel de Controle com Estatísticas para ONGs

|    **Caso de Teste**    |                                                                                     **CT-011 – Painel de Controle ONG**                                                                                      |
| :---------------------: | :----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                                            RF-011 - Sistema deve fornecer painel com estatísticas                                                                            |
|      **Objetivo**       |                                                                             Verificar cálculo e exibição de estatísticas da ONG                                                                              |
|  **Passos Executados**  |                                                      1. Login como ONG<br>2. Acessar "Painel ONG"<br>3. Visualizar estatísticas<br>4. Verificar valores                                                      |
|  **Dados de Entrada**   |                                                                             Dados da organização com pontos, coletas e histórico                                                                             |
| **Resultado Esperado**  |                                              Dashboard exibe: total de pontos de coleta, coletas pendentes, total de coletas confirmadas e peso total coletado                                               |
|  **Resultado Obtido**   | ✅ Dashboard exibindo corretamente:<br>- Pontos de Coleta: 3<br>- Coletas Pendentes: 2<br>- Coletas Confirmadas: 15<br>- Peso Total: 487.5 kg<br>Cards coloridos com ícones, valores em destaque e animações. |
|       **Status**        |                                                                                                 **APROVADO**                                                                                                 |
|     **Observações**     |                                                 Estatísticas calculadas em tempo real. Links rápidos para coletas pendentes. Design responsivo e intuitivo.                                                  |
|     **Evidências**      |     ![Evidência 1 - Painel Dashboard](img/ct011-evidencia-1.png)<br>![Evidência 2 - Estatísticas Detalhadas](img/ct011-evidencia-2.png)<br>![Evidência 3 - Cards de Métricas](img/ct011-evidencia-3.png)     |

---

### CT-012: Conteúdo Educativo sobre Reciclagem

|    **Caso de Teste**    |                                                                                                   **CT-012 – Conteúdo Educativo**                                                                                                   |
| :---------------------: | :---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                                                       RF-012 - Sistema deve disponibilizar conteúdo educativo                                                                                       |
|      **Objetivo**       |                                                                                     Verificar disponibilidade e qualidade do conteúdo educativo                                                                                     |
|  **Passos Executados**  |                                                             1. Acessar página inicial<br>2. Rolar até seção educativa<br>3. Ler conteúdo<br>4. Verificar responsividade                                                             |
|  **Dados de Entrada**   |                                                                                                                 N/A                                                                                                                 |
| **Resultado Esperado**  |                                                                                       Conteúdo educativo visível, bem formatado e responsivo                                                                                        |
|  **Resultado Obtido**   | ✅ Seção com informações sobre:<br>- Importância da reciclagem<br>- Tipos de materiais recicláveis<br>- Como separar corretamente<br>- Impacto ambiental<br>Layout em cards com ícones, texto claro e design responsivo para mobile. |
|       **Status**        |                                                                                                            **APROVADO**                                                                                                             |
|     **Observações**     |                                                                             Conteúdo acessível sem necessidade de login. Linguagem simples e didática.                                                                              |
|     **Evidências**      |                                                                                                                                                                                                                                     |

---

### CT-013: Envio de Feedback sobre Coletas ou Pontos de Coleta

|    **Caso de Teste**    |                                                                                                **CT-013 – Envio de Feedback**                                                                                                |
| :---------------------: | :--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                                                       RF-013 - Sistema deve permitir envio de feedback                                                                                       |
|      **Objetivo**       |                                                                                  Verificar funcionalidade de feedback (estrutura preparada)                                                                                  |
|  **Passos Executados**  |                                                                                            Análise de estrutura de banco de dados                                                                                            |
|  **Dados de Entrada**   |                                                                                                             N/A                                                                                                              |
| **Resultado Esperado**  |                                                                                    Modelo de dados criado e preparado para implementação                                                                                     |
|  **Resultado Obtido**   | ✅ Estrutura preparada:<br>- Modelo GarbageCollectionFeedback criado<br>- Campos: Id, GarbageCollectionId, UserId, Rating, Comment, CreatedAt<br>- Relacionamentos definidos<br>⚠️ Controllers e Views ainda não implementados |
|       **Status**        |                                                                                                   **ESTRUTURA PREPARADA**                                                                                                    |
|     **Observações**     |                                                                     Funcionalidade planejada para próxima iteração. Base de dados já suporta a feature.                                                                      |
|     **Evidências**      |                                                                                                                                                                                                                              |

---

### CT-014: Visualização e Resposta de Feedbacks por Funcionário da ONG

|    **Caso de Teste**    |                                                                                     **CT-014 – Resposta a Feedbacks (ONG)**                                                                                     |
| :---------------------: | :-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------: |
| **Requisito Associado** |                                                                        RF-014 - Funcionário da ONG deve visualizar e responder feedbacks                                                                        |
|      **Objetivo**       |                                                                     Verificar funcionalidade de resposta a feedbacks (estrutura preparada)                                                                      |
|  **Passos Executados**  |                                                                                     Análise de estrutura de banco de dados                                                                                      |
|  **Dados de Entrada**   |                                                                                                       N/A                                                                                                       |
| **Resultado Esperado**  |                                                                                 Modelo de dados com campo para resposta da ONG                                                                                  |
|  **Resultado Obtido**   | ✅ Estrutura preparada:<br>- Campo Response adicionado ao modelo<br>- Campo ResponseDate para registro temporal<br>- Campo ResponseUserId para rastreabilidade<br>⚠️ Interface de resposta ainda não implementada |
|       **Status**        |                                                                                             **ESTRUTURA PREPARADA**                                                                                             |
|     **Observações**     |                                                               Funcionalidade planejada para próxima iteração. Base de dados já suporta a feature.                                                               |
|     **Evidências**      |                                                                                                                                                                                                                 |

---
