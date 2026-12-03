# KI Cremoso

Site público e sistema de encomendas da sorveteria KI Cremoso.

## Estrutura

- `frontend/` — aplicação Angular responsiva.
- `backend/KICremoso.Api/` — API ASP.NET Core Web API.
- `DESIGN.md` — identidade visual e regras de interface.

## Pré-requisitos

- Node.js 20.19+ ou 22.12+ e npm.
- .NET SDK 10.
- Microsoft SQL Server local ou acessível pela rede.

## Frontend

Abra o terminal na raiz do repositório:

```powershell
cd .\frontend
npm install
npm start
```

A aplicação fica disponível em `http://localhost:4200`.

## API e SQL Server

Instale o [SQL Server Express pela página oficial da Microsoft](https://www.microsoft.com/en-us/download/details.aspx?id=108836), garantindo que o **Database Engine** seja instalado. Use a instância padrão `SQLEXPRESS`; o SQL Server Management Studio é opcional. A connection string já aponta para essa instância em `backend/KICremoso.Api/appsettings.json`. Se escolher outro nome de instância, ajuste `ConnectionStrings:Store` ou configure `ConnectionStrings__Store` no ambiente.

```powershell
dotnet ef database update --project .\backend\KICremoso.Api\KICremoso.Api.csproj
dotnet run --project .\backend\KICremoso.Api\KICremoso.Api.csproj
```

O frontend encaminha chamadas `/api` para a API em `http://localhost:5063`. Na página de encomenda, mantenha a API aberta para validar a data da retirada pelo servidor antes de abrir o WhatsApp. A tela inicial, o cardápio, as unidades e a montagem do pedido são páginas separadas.

Se o comando `dotnet ef` não estiver disponível, instale a ferramenta uma vez com `dotnet tool install --global dotnet-ef --version 10.0.11`.

Em desenvolvimento, OpenAPI fica em `/openapi/v1.json`; o catálogo público é `GET /api/catalog` e as unidades estão em `GET /api/units`. Os endereços, horários, telefone e sabores informados já estão cadastrados. As caixas de 5L e 10L aparecem apenas no fluxo de encomenda, com sabores pendentes de confirmação.

## Dados a confirmar e próximas etapas

1. Confirmar quais sabores estão disponíveis no dia a dia; a lista foi organizada conforme as categorias informadas.
2. Confirmar o endereço de rua e número da Filial e os links de iFood.
3. Implementar o painel administrativo, autenticação JWT e gestão de conteúdo.
4. Substituir as ilustrações temporárias por fotografias oficiais dos produtos.
