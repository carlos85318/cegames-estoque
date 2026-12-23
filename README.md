# CeGames Estoque

Oi! Eu sou o Carlos, estudante de Engenharia de Software. Este é o sistema que criei para controlar o estoque, as vendas e o lucro da **CeGames**, minha loja de revenda de games.

![Painel com o resumo do mês](docs/imagens/painel.png)

## Como surgiu a ideia

Quando abri a CeGames, tive dificuldade com duas coisas: controlar o que ainda tinha em estoque e saber o lucro exato que eu estava tendo. Cada venda tem um custo, e às vezes um desconto, então a conta de cabeça nunca fechava direito.

Resolvi juntar a necessidade da loja com o que estudo e criar meu próprio sistema.

## O que ele faz

- **Produtos:** cadastro com custo, preço e quantidade, já mostrando o lucro por unidade.
- **Vendas:** registro com baixa automática no estoque e preço editável, para quando tem desconto.
- **Painel do mês:** total vendido, lucro, produtos que mais deram retorno e aviso de estoque baixo.
- **Login:** só quem tem acesso vê os dados da loja.

### Produtos

![Lista de produtos com custo, preço, lucro e estoque](docs/imagens/produtos.png)

### Registrar venda

![Formulário de venda com quantidade e preço por unidade](docs/imagens/registrar-venda.png)

### Vendas

![Lista de vendas com total e lucro de cada uma](docs/imagens/vendas.png)

Os dados dos prints são fictícios.

## Tecnologias

C#, ASP.NET Core MVC (.NET 10), Entity Framework Core, ASP.NET Core Identity, SQL Server, xUnit, Bootstrap, HTML e CSS.

## Decisões do projeto

- **O lucro antigo não muda.** Cada venda guarda o preço e o custo do dia. Se o produto mudar de preço depois, o histórico continua certo.
- **Não dá para vender mais do que tem.** A venda e a baixa no estoque acontecem na mesma transação: ou grava as duas, ou nenhuma.
- **Produto não é apagado, é desativado.** Assim as vendas antigas não perdem a referência.
- **Dinheiro usa `decimal`.** O tipo `double` pode errar centavos.
- **As datas ficam em UTC** e são mostradas no horário de Brasília, para cada venda cair no mês certo.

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

As contas de lucro, os totais do painel e o fuso horário têm testes unitários. Para rodar:

```
dotnet test
```

## Próximos passos

- Cancelar uma venda registrada por engano
- Vitrine online para os clientes
