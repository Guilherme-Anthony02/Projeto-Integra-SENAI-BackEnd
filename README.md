
# ResPro - Sistema de Gestão de Resíduos Industriais

## Sobre o projeto

O ResPro é um sistema desenvolvido como Projeto Integrador do curso de Programador Full Stack do SENAI, com o objetivo de facilitar a gestão, comercialização e destinação de resíduos industriais.

A plataforma permite que empresas gerenciem seus resíduos e negociem materiais que podem ser reaproveitados por outras empresas, contribuindo para a sustentabilidade e a economia circular.

## Funcionalidades

- Cadastro e gerenciamento de empresas e usuários;
- Autenticação e controle de acesso por cargo;
- Cadastro de resíduos, lotes e locais de armazenamento;
- Marketplace para venda, doação e troca de resíduos;
- Gerenciamento de anúncios;
- Negociações entre empresas;
- Troca de mensagens durante as negociações;
- Registro e acompanhamento de destinações;
- Painéis administrativos e de gestão.

## Tecnologias utilizadas

### Front-end
- Angular
- TypeScript
- HTML
- CSS

### Back-end
- C#
- ASP.NET Core
- Entity Framework Core

### Banco de dados
- MySQL

### Ferramentas
- Git e GitHub
- Visual Studio Code
- Swagger (documentação e testes da API)

## Divisão do projeto

| Integrante | Módulo | Responsabilidade |
|---|---|---|
| Nicollas | A | Sistema e usuários |
| Hélio | B | Gestão de resíduos |
| Ronaldo | C | Marketplace |
| Guilherme | D | Negociações |

## Estrutura do front-end

- component_A: Sistema e usuários.
- component_B: Gestão de resíduos.
- component_C: Marketplace.
- component_D: Negociações.
- shared: Recursos compartilhados entre os módulos.
- environments: Configurações de comunicação com a API.

## Como executar o front-end

Instale as dependências:

```bash
npm install
```

Execute a aplicação:

```bash
ng serve
```

Acesse: http://localhost:4200

## Integração com o back-end

A comunicação entre o front-end e o back-end é realizada por meio de uma API REST.

A URL base da API é centralizada no arquivo `src/environments/environment.ts`.

O sistema foi preparado para trabalhar com dados reais provenientes do banco de dados, sem depender de dados fictícios ou armazenamento local no navegador.

## Status do projeto

Em desenvolvimento. Integração com a API e o banco de dados em andamento.

---

Projeto Integrador - SENAI | Programador Full Stack | 2026
