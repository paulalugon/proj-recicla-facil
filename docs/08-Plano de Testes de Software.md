# Plano de Testes - Recicla Fácil

**Empresa:** Recicla Fácil
**Data:** 26/09/2025  

**Projeto:** Recicla Fácil  
**Equipe:** Alice de Freitas Ferreira, Igor Franklin Cardoso Almeida, Juliana de Lima Oliveira, Marco Antônio Mosso, Mikaella Luiza Crisostomo Souza e Paula Alves de Souza Lugon  

---

## Casos de Teste

### CT 001 – Cadastro de Usuário
**Pré-condições:** Estar na tela de cadastro de usuário.  
**Procedimento:**  
1. O usuário acessa a tela de cadastro.  
2. Seleciona o tipo de usuário (Pessoa Física ou Pessoa Jurídica).  
3. Preenche os campos obrigatórios do formulário de cadastro.  
4. Clica na opção Criar conta.  

**Dados de entrada:**  
- Pessoa Física: Nome completo, CPF, e-mail, senha e endereço.  
- Pessoa Jurídica: Razão social, CNPJ, e-mail, senha e endereço. 
- Pessoa Jurídica ONG: Razão social, CNPJ, e-mail, senha e endereço.  
- Concordar com os termos de uso.  

**Resultado esperado (RE):** O sistema deve exibir uma mensagem confirmando o cadastro realizado com sucesso e salvar os dados do usuário no sistema.  
**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro

---

### CT 002 – Login e Logout de Usuário
**Pré-condições:** Usuário já cadastrado no sistema.  
**Procedimento:**  
1. O usuário acessa a tela de login.  
2. Digita login (e-mail/CPF/CNPJ conforme cadastro) e senha.  
3. Seleciona a opção Entrar.  
4. Após acessar o sistema, seleciona a opção Logout/Sair.  

**Dados de entrada:**  
- Login: usuario@teste.com  
- Senha: 1234  

**Resultado esperado (RE):**  
- Login: o sistema deve autenticar o usuário e direcioná-lo para a página inicial.  
- Logout: o sistema deve encerrar a sessão e redirecionar o usuário para a tela de login.  

**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro  

---

### CT 003 – Visualizar e localizar pontos de coleta próximos
**Pré-condições:** Usuário logado no sistema e com acesso à tela de pontos de coleta.  
**Procedimento:**  
1. O usuário acessa a tela de pontos de coleta.  
2. O sistema permite que o usuário informe um endereço.  
3. O usuário aplica filtros (ex.: tipo de resíduo aceito, distância, horário de funcionamento).  
4. O sistema exibe a lista ordenada dos pontos de coleta mais próximos conforme os filtros.  

**Dados de entrada:**  
- Localização: Av. X, nº 100  
- Filtros: tipo de resíduo = eletrônico; raio = 5 km  

**Resultado esperado (RE):** O sistema deve apresentar uma lista ordenada de pontos de coleta próximos, exibindo nome, endereço e informações relevantes de acordo com os filtros aplicados.  

**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro  

---

### CT 004 – Visualizar instruções específicas de ponto de coleta
**Pré-condições:** Usuário logado no sistema e com a lista de pontos de coleta carregada.  
**Procedimento:**  
1. O usuário acessa a lista de pontos de coleta disponíveis.  
2. Seleciona um ponto de coleta da lista.  
3. O sistema exibe as informações detalhadas do ponto selecionado.  

**Dados de entrada:** Ponto de coleta selecionado: “EcoPonto Centro”  

**Resultado esperado (RE):** O sistema deve exibir as instruções específicas relacionadas ao ponto de coleta selecionado (ex.: horários de funcionamento, tipos de resíduos aceitos, regras de descarte).  

**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro  

---

### CT 005 – Registro de coleta pelo usuário
**Pré-condições:** Usuário logado no sistema e com acesso à tela de busca de ponto de coleta.  
**Procedimento:**  
1. O usuário acessa a tela de busca de ponto de coleta.  
2. Informa os materiais a serem coletados.  
3. Seleciona os tipos de resíduos correspondentes.  
4. Preenche o peso aproximado de cada material.  
5. Confirma o registro clicando em Registrar.  

**Dados de entrada:**  
- Material: Papelão  
- Tipo: Reciclável seco  
- Peso: 5 kg  

**Resultado esperado (RE):** O sistema deve registrar a coleta com sucesso, armazenando os dados informados, e exibir uma mensagem de confirmação do registro.  

**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro  

---

### CT 006 – Consulta de histórico detalhado de coletas
**Pré-condições:** Usuário logado no sistema e com registros de coletas já cadastrados.  
**Procedimento:**  
1. O usuário acessa o menu de Histórico de Coletas.  
2. O sistema exibe a lista de coletas realizadas pelo usuário.  
3. O usuário seleciona uma coleta específica.  
4. O sistema apresenta os detalhes do registro selecionado.  

**Dados de entrada:** Selecionar a data da coleta registrada.  

**Resultado esperado (RE):** O sistema deve exibir o histórico detalhado da coleta selecionada, incluindo informações como materiais, tipos, peso, local e data da coleta.  

**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro  

---

### CT 007 – Gerenciar informações de pontos de coleta (funcionário da ONG)
**Pré-condições:** Usuário logado no sistema como funcionário da ONG e com permissão de gerenciamento.  
**Procedimento:**  
1. O funcionário acessa o menu de Gerenciamento de Pontos de Coleta.  
2. Seleciona um ponto de coleta existente ou opta por cadastrar um novo.  
3. Altera, adiciona ou remove informações (ex.: endereço, horário, tipos de resíduos aceitos, instruções específicas).  
4. Clica em Salvar/Confirmar.  

**Dados de entrada:** Exemplo: alterar horário de funcionamento de “EcoPonto Centro” de 08h–17h para 08h–19h.  

**Resultado esperado (RE):** O sistema deve atualizar as informações do ponto de coleta selecionado com sucesso e exibir uma mensagem de confirmação.  

**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro  

---

### CT 008 – Gerenciar registros de entrega (funcionário da ONG)
**Pré-condições:** Usuário logado como funcionario da ONG e com acesso à tela de revisão de coletas.  
**Procedimento:**  
1. O funcionário acessa o menu de Revisão de Coletas.  
2. O sistema exibe a lista de registros feitos pelos usuários.  
3. O funcionário seleciona um registro específico.  
4. O funcionário confirma a entrega ou edita os dados (ex.: peso, tipo de material, observações).  
5. Clica em Salvar/Confirmar.  

**Dados de entrada:**  
- Registro: Entrega realizada em 15/09/2025, material = plástico, peso informado = 10 kg  
- Alteração: atualizar peso para 12 kg  

**Resultado esperado (RE):** O sistema deve permitir que o funcionário visualize, confirme e edite os registros selecionados, salvando as alterações e exibindo uma mensagem de confirmação.  

**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro  

---

### CT 009 – Cálculo de pontos com base na confirmação da ONG
**Pré-condições:** Usuário logado no sistema e com uma ação registrada que dependa da validação da ONG.  
**Procedimento:**  
1. A ONG acessa o sistema.  
2. A ONG confirma a ação realizada pelo usuário.  
3. O sistema processa a confirmação da ONG.  
4. O sistema atualiza o perfil do usuário com a nova pontuação.  

**Dados de entrada:**  
- Confirmação da ONG sobre a ação registrada pelo usuário  
- Registro da ação realizada pelo usuário  

**Resultado esperado (RE):** O sistema deve calcular corretamente e atribuir os pontos ao usuário, registrando-os em seu perfil.  

**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro  

---

### CT 010 – Exibição do ranking geral de usuários
**Pré-condições:** Usuário logado no sistema e existir pelo menos dois usuários cadastrados com pontuações registradas.  
**Procedimento:**  
1. O usuário acessa o menu de Ranking.  
2. O sistema processa as pontuações dos usuários.  
3. O sistema organiza os usuários em ordem decrescente de pontuação.  
4. O sistema exibe o ranking geral.  

**Dados de entrada:**  
- Pontuações registradas dos usuários  
- Solicitação de acesso ao menu de Ranking  

**Resultado esperado (RE):** O sistema deve exibir corretamente o ranking geral de usuários, mostrando a posição de cada um com base em sua pontuação.  

**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro  

---

### CT 011 – Painel de controle com estatísticas para ONGs
**Pré-condições:** ONG logada no sistema com registros de ações de usuários vinculados.  
**Procedimento:**  
1. A ONG acessa o menu de Painel de Controle.  
2. O sistema coleta os registros de ações vinculadas à ONG.  
3. O sistema processa os dados das ações realizadas.  
4. O sistema exibe o painel de controle com as estatísticas.  

**Dados de entrada:**  
- Registros de ações realizadas pelos usuários vinculados à ONG  
- Solicitação de acesso ao Painel de Controle  

**Resultado esperado (RE):** O sistema deve apresentar corretamente um painel de controle com estatísticas relevantes (ex.: quantidade de ações, pontos distribuídos, participação dos usuários).  

**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro  

---

### CT 012 – Conteúdo educativo sobre reciclagem
**Pré-condições:** Usuário logado no sistema.  
**Procedimento:**  
1. O usuário acessa o menu de Conteúdo Educativo.  
2. O sistema busca os materiais cadastrados sobre reciclagem.  
3. O sistema exibe os conteúdos disponíveis para o usuário.  

**Dados de entrada:**  
- Solicitação de acesso ao menu de Conteúdo Educativo  
- Materiais educativos cadastrados no sistema  

**Resultado esperado (RE):** O sistema deve exibir corretamente os conteúdos educativos sobre reciclagem, permitindo que o usuário visualize o material disponível.  

**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro  

---

### CT 013 – Envio de feedback sobre coletas ou pontos de coleta
**Pré-condições:** Usuário logado no sistema e com coletas realizadas ou pontos de coleta disponíveis no sistema.  
**Procedimento:**  
1. O usuário acessa a área de Feedback.  
2. O sistema exibe a lista de coletas realizadas e/ou pontos de coleta disponíveis.  
3. O usuário seleciona a coleta ou ponto de coleta desejado.  
4. O usuário insere o feedback no campo apropriado.  
5. O usuário confirma o envio do feedback.  
6. O sistema registra e armazena o feedback.  

**Dados de entrada:**  
- Seleção de coleta ou ponto de coleta  
- Texto do feedback inserido pelo usuário  

**Resultado esperado (RE):** O sistema deve registrar corretamente o feedback enviado pelo usuário e associá-lo à coleta ou ponto de coleta selecionado.  

**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro  

---

### CT 014 – Visualização e resposta de feedbacks por funcionário da ONG
**Pré-condições:** Funcionário da ONG logado no sistema e com feedbacks de usuários registrados.  
**Procedimento:**  
1. O funcionário da ONG acessa o menu de Feedbacks.  
2. O sistema exibe a lista de feedbacks recebidos dos usuários.  
3. O funcionário seleciona um feedback específico.  
4. O sistema apresenta os detalhes do feedback selecionado.  
5. O funcionário insere a resposta no campo apropriado.  
6. O funcionário confirma o envio da resposta.  
7. O sistema registra e associa a resposta ao feedback selecionado.  

**Dados de entrada:**  
- Lista de feedbacks recebidos  
- Seleção de feedback pelo funcionário da ONG  
- Texto da resposta inserida pelo funcionário  

**Resultado esperado (RE):** O sistema deve permitir que o funcionário visualize corretamente os feedbacks recebidos e registre as respostas, associando-as aos feedbacks correspondentes.  

**Resultado obtido (RO):**   
**Avaliação:**  
- RE = RO → Não pegou erro  
- RE != RO → Pegou erro  

---