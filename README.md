# ResPro — Back-end

API REST em ASP.NET Core (.NET 8), Entity Framework Core, MySQL (Pomelo) e Swagger.

## Abrir no Visual Studio

1. Extraia o ZIP e abra `ResPro.sln` no Visual Studio 2022 com a carga de trabalho ASP.NET e desenvolvimento Web e o SDK .NET 8.
2. Restaure os pacotes NuGet. Defina `ResPro.Api` como projeto de inicialização.
3. Execute com o perfil `https`. O Swagger ficará em https://localhost:7077/swagger (perfil de desenvolvimento).

## Pastas

- `Controllers/`: endpoints HTTP de cada módulo.
- `DTOs/`: classes de entrada e saída da API; não retorne a entidade Usuario com a senha.
- `Services/`: regras de negócio de cada módulo, quando necessárias.
- `Models/`: entidades do banco; mantidas juntas porque possuem relacionamentos entre módulos.
- `Data/`: contexto Entity Framework, responsável pelo mapeamento do MySQL.
- `Properties/`: configurações de execução do Visual Studio.
- `Program.cs`: registro dos serviços, Swagger, CORS e conexão.

Divisão das pastas de Controllers, DTOs e Services: A — Nicollas (sistema e usuários), B — Hélio (gestão de resíduos), C — Ronaldo (marketplace), D — Guilherme (negociações).

## Configurar MySQL

Use o banco real do projeto, criado previamente pelo grupo. Não há criação automática de banco nem inserção de registros.
No Visual Studio, clique com o botão direito em ResPro.Api > Gerenciar Segredos do Usuário. Configure a chave `ConnectionStrings:ResiControl` com a string real do MySQL. Não publique senhas no GitHub.

Formato (substitua os campos pelos valores reais):

```json
{
  "ConnectionStrings": {
    "ResiControl": "Server=HOST;Port=3306;Database=NOME_DO_BANCO;User=USUARIO;Password=SENHA;"
  }
}
```

Sem configuração, o Swagger pode abrir, mas o contexto não estará registrado. Com a conexão configurada, o MySQL deve estar ligado, pois o provider detecta sua versão.

## Estado atual

A solução enviada não continha entidades nem contexto e apontava para um contexto de aula inexistente. Os 11 models e o mapeamento foram recuperados/reconstituídos a partir da branch `TesteFrontend`, pasta `BackEnd-Residuos`, do repositório `ronaldosm276-oss/Projeto-Integra-SENAI`, com namespaces atualizados para `ResPro.Api`. Os nomes gerados pelo scaffold foram preservados para evitar incompatibilidades. Confira a correspondência com o esquema MySQL atual antes de criar controllers; não foram alteradas as regras de nulabilidade nem executadas migrações. Em particular, a versão recuperada ainda exige DataConclusao e IdEmpresa; qualquer mudança para nullable deve ser coordenada no banco, C# e front-end.

O exemplo WeatherForecast foi retirado. Não há dados fictícios. Controllers, DTOs e Services de negócio estão vazios de propósito: os endpoints, a autenticação real (incluindo autorização e proteção CSRF se forem usados cookies) e os contratos do Angular ainda precisam ser desenvolvidos. O Swagger vazio é esperado nesta etapa. As versões NuGet foram mantidas do projeto enviado e devem ser restauradas no Visual Studio.

## GitHub

Este ZIP não inclui .git, .vs, bin, obj nem credenciais. Para integrar ao repositório existente, copie a pasta organizada para a branch de trabalho e mantenha a pasta .git original. Não apague o front-end.
