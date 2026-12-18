# ResPro - Sistema de Gestão de Resíduos Industriais | Back-end

## Sobre o projeto

O ResPro é um sistema desenvolvido como Projeto Integrador do curso de Programador Full Stack do SENAI, com o objetivo de facilitar a gestão, comercialização e destinação de resíduos industriais.

O back-end é responsável pelo processamento das informações, aplicação das regras de negócio, comunicação com o banco de dados e disponibilização dos recursos para o front-end por meio de uma API REST.

## Funcionalidades previstas

- Cadastro e gerenciamento de empresas e usuários;
- Autenticação e controle de acesso por cargo;
- Cadastro de resíduos, lotes e locais de armazenamento;
- Marketplace para venda, doação e troca de resíduos;
- Gerenciamento de anúncios e imagens;
- Negociações entre empresas;
- Troca de mensagens durante as negociações;
- Registro e acompanhamento de destinações;
- Integração com o front-end Angular.

## Tecnologias utilizadas

### Back-end

- C#
- .NET 8
- ASP.NET Core
- Entity Framework Core
- Pomelo Entity Framework Core MySQL
- API REST

### Banco de dados

- MySQL
- MySQL Workbench

### Ferramentas

- Git e GitHub
- Visual Studio
- Swagger (documentação e testes da API)

## Divisão do projeto

| Integrante | Módulo | Responsabilidade |
|---|---|---|
| Nicollas | A | Sistema e usuários |
| Hélio | B | Gestão de resíduos |
| Ronaldo | C | Marketplace |
| Guilherme | D | Negociações |

Responsabilidades adicionais — Guilherme

Além do desenvolvimento do módulo D, Guilherme atua nas seguintes atividades:

Modelagem e organização do banco de dados;

Revisão de entidades, atributos e relacionamentos;

Organização da arquitetura inicial do front-end e do back-end;

Padronização e correção dos Models;

Configuração do Entity Framework Core e do DbContext;

Configuração da conexão com o MySQL;

Configuração inicial da API, Swagger e CORS;

Criação das constantes compartilhadas;

Preparação dos scripts SQL e dos dados de teste;

Organização dos repositórios e branches no GitHub;

Integração dos módulos desenvolvidos pela equipe;

Elaboração da documentação técnica e das instruções de desenvolvimento;

Identificação e correção de inconsistências na estrutura compartilhada do sistema.

## Estrutura do back-end

- **Banco_Dados:** scripts SQL, dados fictícios e modelagem do banco de dados.
- **Constantes:** valores fixos e padronizados utilizados no sistema.
- **Controllers:** responsáveis pelo recebimento das requisições HTTP.
- **DTOs:** objetos utilizados na transferência de dados entre o front-end e o back-end.
- **Data:** configuração do contexto e mapeamento do banco de dados.
- **Models:** classes que representam as entidades do banco de dados.
- **Services:** responsáveis pelas regras de negócio do sistema.
- **Properties:** configurações

## Atualização do banco de dados

Para bancos já criados, execute uma vez `Banco_Dados/AtualizarImagemResiduo.sql` e `Banco_Dados/PermitirAdministradorGlobal.sql` no schema usado pela conexão `ResiControl`. Bancos novos devem ser criados com a versão atualizada de `Banco_Dados/CriarBanco.sql`.

### Administrador global local

O administrador global não precisa estar associado a uma empresa. Para criá-lo, aplique `Banco_Dados/PermitirAdministradorGlobal.sql` e configure os valores `BootstrapAdmin:Email`, `BootstrapAdmin:Password`, `BootstrapAdmin:Name`, `BootstrapAdmin:Cpf` e `BootstrapAdmin:Phone` usando **Manage User Secrets** no Visual Studio. O bootstrap cria a conta somente se o e-mail ainda não existir; não redefine a senha de uma conta existente. Os dados devem ficar em User Secrets ou em variáveis de ambiente, nunca em `appsettings.json` versionado.

A senha deve ter de 8 a 128 caracteres, incluindo maiúscula, minúscula, número e símbolo. O usuário é criado como `ADMINISTRADOR` com senha armazenada em hash.

## Integração local com o Angular

A API deve ser iniciada pelo perfil HTTPS em `https://localhost:7077`. O servidor Angular encaminha `/api` para esse endereço por meio do proxy de desenvolvimento.
