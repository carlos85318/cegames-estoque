# CeGames Estoque

Oi! Eu sou o Carlos, estudante de Engenharia de Software, e este é o sistema que estou criando para a **CeGames**, minha loja de revenda de games.

## Por que ele existe

Quem revende precisa saber três coisas: o que tem em estoque, quanto pagou e quanto lucrou de verdade. Resolvi criar meu próprio sistema para responder isso rápido e aprender no caminho.

## O que ele vai fazer

- [x] Cadastrar produtos com custo, preço e quantidade
- [x] Registrar vendas e dar baixa no estoque automaticamente
- [x] Mostrar o lucro por item e o total do mês
- [x] Ter login para proteger os dados

Mais para a frente, quero colocar uma vitrine online para os clientes.

## Tecnologias

C#, ASP.NET Core MVC, Entity Framework Core, ASP.NET Core Identity, SQL Server, xUnit, HTML e CSS.

## Como rodar

1. Instale o .NET 10 e o SQL Server Express.
2. Crie o banco:

```
dotnet tool install --global dotnet-ef
dotnet ef database update --project CeGames.Web
```

3. Abra o `CeGames.slnx` no Visual Studio e aperte F5.
4. Na primeira vez, o sistema pede para criar o usuário da loja.

## Testes

As contas de lucro, os totais do painel e o fuso horário têm testes unitários com xUnit. Para rodar:

```
dotnet test
```

## Como está hoje

Em desenvolvimento. Vou marcando a lista acima conforme cada parte ficar pronta.

Os dados usados aqui são fictícios.
