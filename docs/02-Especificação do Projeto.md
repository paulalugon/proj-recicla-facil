# Especificações do Projeto  

<span style="color:red">Pré-requisitos: <a href="01-Documentação de Contexto.md"> Documentação de Contexto</a></span>  
---

## Personas  

### Persona 1: Ana, a Cidadã Consciente  
- **Perfil:** 32 anos, publicitária, mora em apartamento na cidade. Se preocupa com o meio ambiente e tenta ser mais sustentável no dia a dia.  
- **Motivações:** Quer fazer a coisa certa e reciclar, mas se sente perdida. A ideia de ganhar pontos a motiva a começar.  
- **Frustrações:** Não sabe onde levar materiais que a coleta pública não pega (como eletrônicos e pilhas). Acha o processo trabalhoso e desorganizado.  
- **Cenário de uso:** Acumula uma sacola de garrafas PET e caixas de papelão em casa e precisa encontrar um lugar próximo para levar.  

---

### Persona 2: Sr. João, o Coordenador da Cooperativa  
- **Perfil:** 58 anos, coordenador de uma cooperativa de catadores, há mais de 20 anos no setor.  
- **Motivações:** Aumentar o volume de materiais recebidos para garantir renda melhor à equipe e gerar empregos.  
- **Frustrações:** Falta de visibilidade da cooperativa e materiais recebidos em baixa qualidade por falta de informação da população.  
- **Cenário de uso:** Precisa de uma ferramenta para gerenciar recebimento de coletas, divulgar os materiais aceitos e organizar a logística.  

---

### Persona 3: Carlos, o Empresário Consciente  
- **Perfil:** 54 anos, proprietário de uma pequena empresa de TI. Gera papel, toners, plásticos e lixo eletrônico.  
- **Motivações:** Busca responsabilidade socioambiental e uma forma legal e prática de descarte.  
- **Frustrações:** Dificuldade em encontrar pontos que aceitem grandes volumes e tipos específicos de resíduos.  
- **Cenário de uso:** Necessita de parceiro confiável para descartar em grande volume e, se possível, agendar coletas.  

---

### Persona 4: Dona Lúcia, a Aposentada Consciente  
- **Perfil:** 67 anos, aposentada, mora sozinha em bairro residencial. Separa alguns recicláveis, mas não entende bem as regras.  
- **Motivações:** Quer deixar um mundo melhor para os netos e sente orgulho em fazer sua parte.  
- **Frustrações:** Dificuldade em diferenciar tipos de plástico e vidro, além da falta de informações claras.  
- **Cenário de uso:** Acessa a plataforma para consultar o guia de descarte e encontrar onde levar lâmpadas queimadas.  

---

### Persona 5: Adriana, Diretora de uma Creche  
- **Perfil:** 51 anos, diretora de creche em bairro residencial. Busca engajar alunos e pais na reciclagem.  
- **Motivações:** Contribuir para o meio ambiente e ensinar hábitos sustentáveis.  
- **Frustrações:** Falta de pontos de coleta próximos e ausência de histórico das reciclagens realizadas.  
- **Cenário de uso:** Propõe desafio de reciclagem aos alunos, usando a aplicação para organizar entregas e recompensas.  

---

## Histórias de Usuários  

| EU COMO... `PERSONA` | QUERO/PRECISO ... `FUNCIONALIDADE`                | PARA ... `MOTIVO/VALOR`                                       |
| -------------------- | ------------------------------------------------- | ------------------------------------------------------------- |
| Ana                  | Encontrar um ponto de coleta próximo à minha casa | Não precisar me deslocar muito para reciclar                  |
| Ana                  | Registrar os materiais entregues                  | Acumular pontos e subir no ranking                            |
| Ana                  | Consultar o ranking dos usuários                  | Me motivar e competir de forma saudável                       |
| Ana                  | Receber dicas de separação do lixo                | Evitar entregar materiais misturados                          |
| Sr. João             | Cadastrar minha cooperativa na plataforma         | Ser encontrado e receber mais materiais                       |
| Sr. João             | Atualizar lista de materiais aceitos              | Garantir que só recebamos materiais adequados                 |
| Sr. João             | Ver histórico de recebimento de coletas                          | Planejar a logística de forma eficiente                       |
| Sr. João             | Acessar estatísticas de recebimento               | Medir impacto, atrair parceiros e motivar a equipe            |
| Carlos               | Encontrar pontos que aceitem grandes volumes      | Descartar resíduos de forma adequada e segura                 |
| Carlos               | Registrar histórico visual da reciclagem          | Acompanhar impacto ambiental e relatórios de sustentabilidade |
| Carlos               | Consultar pontuação e ranking da empresa          | Incentivar e recompensar colaboradores                        |
| Carlos               | Acessar guias de separação corporativa            | Treinar funcionários e garantir materiais de qualidade        |
| Dona Lúcia           | Acessar guia simples sobre separação              | Não ficar confusa com os diferentes materiais                 |
| Dona Lúcia           | Localizar pontos próximos para resíduos especiais | Saber onde descartar pilhas e lâmpadas                        |
| Adriana              | Cadastrar a creche na plataforma                  | Organizar ações de reciclagem com alunos e pais               |
| Adriana              | Encontrar pontos próximos de coleta               | Levar resíduos da creche de forma correta                     |
| Adriana              | Acessar histórico da creche                       | Compartilhar impacto coletivo com alunos e pais               |
| Adriana              | Premiar alunos com pontos da creche               | Reforçar hábitos corretos de descarte                         |

---

## Requisitos  

### Requisitos Funcionais  

| ID    | Descrição do Requisito                                                                                                 | Prioridade | Escopo     |
| ----- | ---------------------------------------------------------------------------------------------------------------------- | ---------- | ---------- |
| RF-01 | O sistema deve permitir o cadastro de usuários (Pessoa Física, Pessoa Jurídica, Funcionários de ONG).                  | ALTA       | Entregável |
| RF-02 | O sistema deve permitir que o usuário faça login e logout.                                                             | ALTA       | Entregável |
| RF-03 | O sistema deve permitir que o usuário visualize e localize pontos de coleta próximos, em lista ordenada e com filtros. | ALTA       | Entregável |
| RF-04 | O sistema deve permitir que o usuário visualize instruções específicas de cada ponto de coleta.                        | BAIXA      | Entregável |
| RF-05 | O sistema deve permitir que o usuário registre uma coleta (materiais, tipos, peso, etc.).                              | ALTA       | Entregável |
| RF-06 | O sistema deve permitir que o usuário consulte um histórico detalhado de coletas.                                      | ALTA       | Entregável |
| RF-07 | Funcionários da ONG devem poder gerenciar informações sobre pontos de coleta.                                          | ALTA       | Entregável |
| RF-08 | Funcionários da ONG devem poder visualizar, confirmar e editar registros de entrega feitos pelos usuários.             | MÉDIA      | Entregável |
| RF-09 | O sistema deve calcular e atribuir pontos ao usuário com base na confirmação da ONG.                                   | ALTA       | Entregável |
| RF-10 | O sistema deve exibir um ranking geral de usuários.                                                                    | MÉDIA      | Entregável |
| RF-11 | O sistema deve fornecer um painel de controle com estatísticas para ONGs.                                              | ALTA       | Entregável |
| RF-12 | O sistema deve disponibilizar conteúdo educativo sobre reciclagem.                                                     | BAIXA      | Entregável |
| RF-13 | O usuário deve poder enviar feedback sobre coletas ou pontos de coleta.                                                | BAIXA      | Desejável  |
| RF-14 | Funcionários da ONG devem poder visualizar e responder feedbacks.                                                      | BAIXA      | Desejável  |

---


### Requisitos Não Funcionais  

| ID     | Descrição do Requisito                                                                |
| ------ | ------------------------------------------------------------------------------------- |
| RNF-01 | O sistema deve ser responsivo e acessível em dispositivos móveis e desktop.           |
| RNF-02 | A arquitetura deve ser escalável para aumento de usuários e parceiros.                |
| RNF-03 | O sistema deve usar banco relacional SQL para persistência dos dados.                 |
| RNF-04 | O tempo de resposta deve ser inferior a 2 segundos na maioria das requisições.        |
| RNF-05 | A interface deve seguir padrões de acessibilidade (incluindo PCD).                    |
| RNF-06 | A aplicação deve calcular corretamente a localização entre usuário e ponto de coleta. |

---

## Restrições  

| ID    | Restrição                                                                                       |
| ----- | ----------------------------------------------------------------------------------------------- |
| RE-01 | O projeto deve ser concluído dentro do cronograma da disciplina.                                |
| RE-02 | O projeto precisa usar tecnologias definidas pela PUC (MVC com ASP.NET).                        |
| RE-03 | O projeto não possui investimento financeiro.                                                   |
| RE-04 | A aplicação requer acesso à internet para funcionar.                                            |
| RE-05 | O projeto depende da adesão das ONGs para cadastro dos pontos de coleta.                        |
| RE-06 | O projeto dependerá de fonte externa para cálculo da distância entre usuário e ponto de coleta. |

---

## Diagrama de Casos de Uso  

![Diagrama de Casos de Uso](https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-2-e2-proj-int-t4-ads-2-t4-recicla-facil/blob/main/docs/img/diagrama_caso_de_uso.png "Diagrama de Casos de Uso")


**Atores identificados:** Pessoa Física, Pessoa Jurídica, Funcionário de ONG.  

| Atores                 | Caso de Uso                        | Descrição                                              |
| ---------------------- | ---------------------------------- | ------------------------------------------------------ |
| Funcionário da ONG     | Criar/Atualizar pontos de coleta   | Adicionar ou editar locais de coleta.                  |
| Funcionário da ONG     | Confirmar/Editar Entrega de Coleta | Validar e ajustar entregas registradas.                |
| Funcionário da ONG     | Acessar feedback sobre coleta      | Visualizar e responder comentários dos doadores.       |
| Funcionário da ONG     | Criar instruções específicas       | Definir orientações detalhadas de coleta.              |
| Pessoa Física/Jurídica | Localizar ponto de coleta          | Encontrar locais disponíveis para entrega de resíduos. |
| Pessoa Física/Jurídica | Registrar entrega de coleta        | Informar que uma entrega foi ou será realizada.        |
| Pessoa Física/Jurídica | Enviar feedback sobre coleta       | Deixar sugestões ou reclamações.                       |
| Todos                  | Cadastro e Login                   | Cadastrar-se no sistema e autenticar acesso.           |
| Todos                  | Consultar histórico de coletas     | Visualizar registros de entregas feitas.               |
| Todos                  | Consultar ranking geral            | Visualizar classificação dos usuários.                 |
| Todos                  | Acessar instruções gerais          | Consultar regras gerais e guias para coletas.          |
| Todos                  | Acessar instruções específicas     | Consultar regras específicas e guias para coletas.     |
