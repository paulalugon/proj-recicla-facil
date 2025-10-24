# Template Padrão da Aplicação

O template padrão da aplicação **Recicla Fácil** foi desenvolvido utilizando o padrão MVC (Model-View-Controller), garantindo uma interface moderna e acessível. A identidade visual foi construída com foco em sustentabilidade, utilizando tons de verde e elementos visuais relacionados à reciclagem.

## Identidade Visual

### Paleta de Cores

A paleta de cores foi cuidadosamente selecionada para transmitir sustentabilidade e confiança:

| Cor             | Código Hexadecimal | Uso                                      |
| --------------- | ------------------ | ---------------------------------------- |
| Verde Principal | `#28a745`          | Elementos principais, botões e destaques |
| Verde Escuro    | `#218838`          | Hover de botões e navbar                 |
| Verde Claro     | `#d4edda`          | Backgrounds suaves e alertas de sucesso  |
| Azul Acento     | `#007bff`          | Links e elementos informativos           |
| Cinza Claro     | `#f8f9fa`          | Background geral da aplicação            |
| Cinza Escuro    | `#343a40`          | Textos e footer                          |

### Tipografia

A aplicação utiliza uma stack de fontes modernas e legíveis:
- Fonte padrão: `-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif`
- Tamanho base: 16px
- Line-height: 1.6 para melhor legibilidade

## Estrutura do Layout

### Navbar (Barra de Navegação)

A navbar apresenta design moderno com gradiente verde e está presente em todas as páginas:

**Características:**
- Background com gradiente (verde principal para verde escuro)
- Logo com ícone de reciclagem (♻️) + texto "Recicla Fácil"
- Menu responsivo com Bootstrap (collapse em dispositivos móveis)
- Ícones do Bootstrap Icons para cada item do menu
- Efeitos de hover com transformação e mudança de cor

**Itens de Menu:**
- **Usuário não logado:**
  - Início
  - Entrar
  - Cadastrar

- **Usuário comum logado (PF/PJ):**
  - Início
  - Pontos de Coleta
  - Minhas Coletas
  - Ranking
  - Nome do usuário
  - Sair

- **Usuário ONG logado:**
  - Início
  - Pontos de Coleta
  - Minhas Coletas
  - Ranking
  - Painel ONG
  - Nome do usuário
  - Sair

### Botões

Todos os botões possuem estilo consistente:
- Bordas arredondadas (8px)
- Padding de 0.6rem 1.5rem
- Sombra suave
- Efeito hover com elevação (translateY -2px)
- Gradientes de cor para cada tipo:
  - Success: verde
  - Primary: azul
  - Danger: vermelho
  - Warning: amarelo
  - Info: ciano

**Tamanhos:**
- Small (btn-sm): 0.4rem 1rem
- Normal: 0.6rem 1.5rem
- Large (btn-lg): 0.8rem 2rem

### Formulários

Os campos de formulário seguem padrão consistente:
- Bordas arredondadas (8px)
- Borda sólida de 2px em cinza claro
- Padding de 0.75rem
- Focus com borda verde e sombra suave
- Labels em negrito com cor #555

## Ícones

A aplicação utiliza **Bootstrap Icons 1.10.0** para todos os ícones, garantindo consistência visual e carregamento rápido. Exemplos de uso:
- `bi-house-door`: Início
- `bi-geo-alt`: Pontos de Coleta
- `bi-clipboard-check`: Coletas
- `bi-trophy`: Ranking
- `bi-speedometer2`: Painel
- `bi-person-circle`: Usuário
- `bi-box-arrow-right`: Sair
- `bi-box-arrow-in-right`: Entrar
- `bi-person-plus`: Cadastrar

## Tecnologias Utilizadas

### Frontend
- **Bootstrap 5.3.0**: Framework CSS responsivo
- **Bootstrap Icons 1.10.0**: Biblioteca de ícones
- **CSS3 Customizado**: Estilos personalizados com variáveis CSS
- **JavaScript**: Interações e comportamentos dinâmicos

### Backend
- **C#**: Linguagem de programação backend

### Arquitetura
- **MVC Pattern**: Separação clara de responsabilidades