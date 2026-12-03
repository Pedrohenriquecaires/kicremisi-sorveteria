# KI Cremoso — Guia de identidade visual

> Uma sorveteria de bairro com sabor, cor e praticidade: laranja vibrante, azul refrescante e branco como base para deixar os produtos brilharem.

**Tema:** claro  
**Produto:** site público, catálogo e sistema de encomendas para KI Cremoso  
**Referência:** organização e nível de detalhe do `DESIGN.md` anexado. A referência visual da Brex não representa a marca e não deve ser reproduzida.

Este guia adapta a estrutura de tokens e componentes da referência à foto da logo e aos requisitos do projeto. A logo usa um campo laranja intenso, letras azuis com contorno amarelo e elementos de sorvete; no produto digital, o laranja e o azul são as cores de marca, o branco organiza a leitura e amarelo fica restrito a pequenos realces inspirados no contorno da logo. As cores listadas são uma interpretação visual da imagem e devem ser refinadas quando houver arquivos oficiais da marca.

## Identidade e direção visual

A interface deve transmitir uma sorveteria acessível, apetitosa e confiável. Usar fotografia real de produtos como principal elemento emocional, com superfícies limpas e áreas de cor bem definidas. A linguagem é alegre sem parecer infantil: tipografia amigável, títulos expressivos, formas arredondadas com moderação e hierarquia clara.

O laranja chama para ações e novidades. O azul representa navegação, confiança e informação. O branco domina as áreas de leitura e deixa fotos e cores respirarem. O amarelo da logo é uma cor auxiliar, nunca uma quarta cor dominante.

## Tokens — Cores

| Nome | Valor | Token | Uso |
|---|---|---|---|
| Laranja Cremoso | `#F58220` | `--color-orange` | Ação principal, destaques, promoções e detalhes da marca. |
| Laranja Escuro | `#D96512` | `--color-orange-dark` | Hover, estados ativos e texto sobre fundos claros quando necessário. |
| Azul KI | `#0877B9` | `--color-blue` | Navegação, links, títulos de apoio e elementos de confiança. |
| Azul Profundo | `#075486` | `--color-blue-dark` | Hover e fundos azuis com contraste para texto branco. |
| Amarelo Logo | `#FFD928` | `--color-yellow` | Pequenos detalhes, selos e contornos decorativos. Evitar texto pequeno nesta cor. |
| Branco | `#FFFFFF` | `--color-white` | Fundo principal, cartões e texto sobre fundos escuros. |
| Neve | `#FFF9F1` | `--color-cream` | Fundo alternativo quente para seções e áreas de destaque. |
| Azul Gelo | `#EAF6FC` | `--color-blue-tint` | Fundos informativos, filtros selecionados e blocos suaves. |
| Laranja Claro | `#FFF0E2` | `--color-orange-tint` | Fundo de promoção, etiquetas e chamadas secundárias. |
| Texto | `#243443` | `--color-text` | Texto principal e títulos em fundos claros. |
| Texto Suave | `#5F6D78` | `--color-text-muted` | Descrições, instruções e metadados. |
| Borda | `#E4E9ED` | `--color-border` | Divisórias, cartões e campos de formulário. |
| Sucesso | `#287A4B` | `--color-success` | Confirmações e estados concluídos, apenas com texto/ícone junto à cor. |
| Erro | `#B83232` | `--color-danger` | Erros e validações, sempre acompanhados de mensagem clara. |

### Regras de contraste e uso

- Usar texto branco em botões laranja escuro ou azul profundo. Para o laranja principal, verificar contraste em texto pequeno; se não atingir legibilidade, usar `--color-orange-dark`.
- Não usar amarelo como cor de texto em fundo branco. Reservar o amarelo para detalhes visuais e fundos de selo com texto escuro.
- Disponibilidade e esgotado devem ter rótulos textuais além de qualquer cor ou ícone.
- Promoções podem combinar fundo laranja claro com texto laranja escuro; não preencher toda a página de laranja.
- Manter fotos de produto sem filtros que alterem as cores reais dos sabores.

## Tokens — Tipografia

### Nunito Sans — interface e textos

Família arredondada e legível para navegação, textos, formulários, botões e painel administrativo. Usar pesos 400, 500, 600 e 700. Fallback: `Arial, sans-serif`.

### Baloo 2 — títulos de marca

Usar com moderação em títulos de campanha, chamadas curtas e pequenos destaques. Evitar em textos longos, formulários e tabelas. Se a fonte não estiver disponível, usar Nunito Sans 800. Fallback: `Nunito Sans, sans-serif`.

### Escala tipográfica

| Papel | Tamanho | Peso | Entrelinha | Uso |
|---|---:|---:|---:|---|
| Micro | 12px | 600 | 1.4 | Etiquetas e apoio curto. |
| Texto pequeno | 14px | 400–600 | 1.5 | Metadados e instruções. |
| Texto base | 16px | 400 | 1.55 | Parágrafos e formulários. |
| Subtítulo | 20px | 600 | 1.35 | Seções de cartão. |
| Título de cartão | 24px | 700 | 1.25 | Produtos e grupos. |
| Título de seção | 32px | 700–800 | 1.2 | Seções principais. |
| Título de página | 40–48px | 800 | 1.1 | Hero e cabeçalhos de página. |

Em telas estreitas, reduzir títulos de página para 32–36px e preservar linhas curtas. Evitar texto todo em caixa alta, tracking muito apertado e parágrafos centralizados longos.

## Tokens — Espaçamento, formas e layout

**Unidade base:** 8px  
**Densidade:** confortável, com foco na navegação mobile e na leitura rápida do catálogo.

| Token | Valor |
|---|---:|
| `--space-1` | 4px |
| `--space-2` | 8px |
| `--space-3` | 12px |
| `--space-4` | 16px |
| `--space-6` | 24px |
| `--space-8` | 32px |
| `--space-12` | 48px |
| `--space-16` | 64px |

- Conteúdo máximo: 1200px; margens laterais de 20–24px no celular e 32px ou mais em telas largas.
- Intervalo entre seções: 48–72px em desktop e 36–48px em mobile.
- Cartões: 20–24px de preenchimento em desktop e 16px em mobile.
- Cantos: 8px para campos e etiquetas, 14px para cartões, 999px apenas para chips e pílulas.
- Usar sombra suave apenas para elementos flutuantes ou para separar cartões sobre fundos; a borda continua sendo a separação principal.
- Grade responsiva: 2 colunas de produtos em celulares largos, 1 coluna em telas muito estreitas quando o conteúdo exigir, 3–4 colunas em desktop.

## Superfícies e elevação

| Nível | Superfície | Uso |
|---|---|---|
| Base | Branco `#FFFFFF` | Página, navegação e conteúdo principal. |
| Alternativa | Neve `#FFF9F1` | Faixas de apresentação e conteúdo editorial. |
| Informação | Azul Gelo `#EAF6FC` | Avisos, explicações e etapas do pedido. |
| Promoção | Laranja Claro `#FFF0E2` | Ofertas, chamadas para encomenda e novidades. |
| Cartão | Branco com borda `#E4E9ED` | Produtos, unidades e formulários. |
| Marca | Azul Profundo ou Laranja Escuro | Faixas curtas de alto destaque, rodapé e botões com texto branco. |

## Componentes

### Cabeçalho e navegação

Cabeçalho branco, logo oficial à esquerda e navegação simples: Início, Cardápio, Encomendas, Unidades e Contato. Ação principal “Faça sua encomenda” em botão laranja escuro com texto branco. No celular, usar menu compacto com áreas de toque de pelo menos 44px. A logo deve preservar proporção e área de respiro; não recriar lettering com texto genérico.

### Banner principal

Usar fotografia apetitosa de sorvetes ou produtos da loja com recorte responsivo. Combinar uma chamada curta, descrição de uma ou duas linhas e ações “Ver cardápio” e “Montar encomenda”. A composição pode usar bloco laranja ou azul como apoio, sem cobrir o produto. Não inventar endereço, avaliações, prêmios ou dados da empresa.

### Botões

- **Primário:** laranja escuro, texto branco, raio 10px, altura mínima 44px. Para ações de maior intenção: encomendar, enviar solicitação.
- **Secundário:** branco ou azul gelo, contorno azul, texto azul profundo. Usar para cardápio e ações de navegação.
- **Terciário:** texto azul com ícone; sem preenchimento para links auxiliares.
- **iFood e WhatsApp:** usar seus nomes e ícones de forma reconhecível, respeitando as cores próprias quando aplicável; manter a hierarquia da marca da sorveteria.
- Estados hover, foco, pressionado e desabilitado devem ser visíveis e consistentes.

### Cartão de produto

Cartão branco com borda discreta, foto de proporção consistente e cantos de 12–14px. Mostrar nome, descrição breve, preço em reais, sabores ou categoria quando relevante e estado “Disponível” ou “Esgotado”. Ação “Ver detalhes” ou “Escolher para encomenda”. Não esconder preço nem usar foto genérica como se fosse imagem oficial.

### Catálogo e filtros

Organizar por categorias definidas: Picolés tradicionais, Picolé Skimo, Copões, Potes de 1,5L, Caixas de 5L e Caixas de 10L. Filtros devem ser chips azuis ou neutros com estado selecionado claramente indicado. Mostrar aviso de que a disponibilidade pode mudar ao longo do dia. Sabores esgotados continuam visíveis e selecionáveis no fluxo de encomenda, com explicação de que a fabricação será confirmada pela loja.

### Preços de atacado

Apresentar a regra junto às categorias elegíveis, em linguagem simples: o preço promocional vale para todas as unidades da categoria ao atingir o mínimo, e os sabores podem ser misturados. O resumo da encomenda deve mostrar quantidade, preço unitário aplicado, economia quando calculável e subtotal. Não prometer desconto em categorias sem atacado.

### Fluxo de encomenda

Formulário em etapas com indicador de progresso: produtos e quantidades; distribuição de sabores; carrinho e datas; dados do cliente e retirada; revisão e abertura do WhatsApp. No celular, manter resumo do total acessível sem cobrir campos. Usar validação junto ao campo, mensagens em linguagem comum e preservar entradas ao avançar/voltar.

Aplicar regras de negócio sem depender da cor: antecedência mínima de 7 dias completos, soma de sabores igual à quantidade por categoria, atacado calculado sobre a categoria, carrinho opcional com devolução entre a retirada e até 5 dias depois, e mesma unidade para retirada/devolução. Exibir o valor do carrinho como “A confirmar”. A tela de revisão deve esclarecer que abrir o WhatsApp não envia nem confirma o pedido.

### Resumo/carrinho de encomenda

Painel claro com linhas por categoria, sabores e quantidades, subtotais e total dos produtos. Separar o valor do carrinho, que permanece a confirmar. A ação final deve dizer “Continuar no WhatsApp” ou “Abrir WhatsApp para enviar”. A mensagem preparada abre no WhatsApp do próprio cliente e requer envio e confirmação manual.

### Promoções e avisos

Faixas curtas em laranja claro ou azul gelo, com ícone, título e período apenas quando informado. Evitar banners intrusivos e carrossel automático. O administrador deve conseguir publicar e remover avisos. Não exibir promoção sem dados cadastrados.

### Unidades

Apresentar Matriz e Filial em cartões equivalentes: nome, endereço, horário, telefone/WhatsApp, mapa, “Como chegar” e link do iFood. Os dados são configuráveis no painel e devem aparecer como pendentes internamente enquanto não forem fornecidos; não publicar conteúdo inventado.

### Painel administrativo

Usar o mesmo sistema visual em versão mais funcional: navegação lateral no desktop, navegação compacta no celular, fundo branco/neve, azul para navegação e laranja para ações principais. Tabelas devem permitir leitura rápida de preço e disponibilidade. Alterar estado do sabor em um controle direto com rótulo textual. Separar claramente solicitações recebidas de encomendas confirmadas.

### Formulários e campos

Rótulo sempre visível acima do campo, foco azul bem contrastado, borda neutra, ajuda curta quando necessária e erro junto ao campo. Usar teclado apropriado em celular para telefone, quantidade e datas. Não depender apenas de placeholder para explicar o campo.

### Rodapé

Fundo azul profundo ou laranja escuro, com texto branco e links legíveis. Incluir navegação essencial, contato, unidades, Instagram, WhatsApp e iFood conforme dados cadastrados. Evitar muitas colunas no celular; empilhar os grupos.

## Iconografia e fotografia

- Preferir ícones de linha consistentes, simples e reconhecíveis; usar azul em ações secundárias e laranja em destaque.
- Fotografia real de picolés, copões, potes, caixas e eventos é o principal recurso visual. Usar imagens otimizadas, recorte coerente e texto alternativo descritivo.
- A imagem de referência da logo é promocional e não deve ser tratada automaticamente como arquivo de logo transparente. Usar o arquivo oficial quando fornecido.
- Não acrescentar imagens de produtos inexistentes, preços fictícios, avaliações ou outras unidades como fatos.

## Acessibilidade e comportamento responsivo

- Garantir contraste adequado, navegação por teclado, foco visível e rótulos acessíveis para campos e ícones.
- Informar erros e estados com texto, não apenas por cor.
- Respeitar preferência por movimento reduzido; evitar animações que atrasem o uso.
- Projetar primeiro para celular: botões largos, formulário em uma coluna, resumo acessível e menus simples.
- Não permitir rolagem horizontal da página. Tabelas administrativas podem virar cartões ou ter rolagem própria.

## Tom de voz

Próximo, acolhedor, direto e brasileiro. Usar nomes simples e instruções claras: “Escolha seus sabores”, “Confira seu pedido” e “A disponibilidade será confirmada pela loja”. Evitar linguagem corporativa, excesso de exclamações e afirmações promocionais sem comprovação.

## Diretrizes de uso

### Fazer

- Repetir laranja, azul e branco de forma equilibrada e consistente.
- Dar prioridade à foto, ao nome e ao preço nos cartões de produto.
- Mostrar as regras relevantes antes de o cliente finalizar a solicitação.
- Tratar teclado, foco, mensagens e toque como parte do desenho da interface.
- Usar conteúdo real fornecido pela sorveteria; manter dados não fornecidos configuráveis.

### Evitar

- Reproduzir a aparência financeira, monocromática ou de cor única da referência Brex.
- Introduzir cores fortes adicionais ou usar amarelo como destaque dominante.
- Dar ao site aparência infantil, usar fontes decorativas em textos longos ou exagerar em gradientes e ilustrações.
- Sugerir estoque numérico, checkout próprio, entrega própria ou envio automático pelo WhatsApp.
- Apresentar solicitação como encomenda confirmada antes da validação do proprietário.

## Stack e limites de implementação

Este guia visual não altera os requisitos técnicos do projeto. Manter frontend e backend separados e conectados por API REST.

- **Frontend:** Angular, TypeScript, HTML5 e CSS3. Bootstrap ou Angular Material podem ser adotados para componentes, mantendo os tokens e a identidade desta especificação.
- **Backend:** C#, ASP.NET Core Web API, Entity Framework Core e JWT para proteger a área administrativa.
- **Banco de dados:** Microsoft SQL Server.
- **Apoio:** Git/GitHub, Swagger/OpenAPI e armazenamento adequado de imagens dos produtos.
- Separar componentes, serviços, entidades, DTOs, validações e acesso a dados. Regras comerciais e cálculos financeiros devem ser validados no backend; a interface também pode antecipar o resultado para orientar o cliente.
- Não substituir essas tecnologias sem justificativa técnica prévia. Priorizar código limpo, segurança, escalabilidade e facilidade de manutenção.

## Referência rápida

| Elemento | Direção |
|---|---|
| Fundo principal | Branco `#FFFFFF` |
| Ação principal | Laranja escuro `#D96512` com texto branco |
| Navegação e apoio | Azul `#0877B9` / azul profundo `#075486` |
| Destaque auxiliar | Amarelo `#FFD928`, em pequenos detalhes |
| Texto principal | `#243443` |
| Cartões | Branco, borda `#E4E9ED`, cantos 14px |
| Fonte de interface | Nunito Sans |
| Fonte de títulos de marca | Baloo 2, com moderação |
| Sensação | Acolhedora, apetitosa, clara e confiável |

## CSS Custom Properties

```css
:root {
  color-scheme: light;

  /* Marca */
  --color-orange: #F58220;
  --color-orange-dark: #D96512;
  --color-orange-tint: #FFF0E2;
  --color-blue: #0877B9;
  --color-blue-dark: #075486;
  --color-blue-tint: #EAF6FC;
  --color-yellow: #FFD928;

  /* Neutros e estados */
  --color-white: #FFFFFF;
  --color-cream: #FFF9F1;
  --color-text: #243443;
  --color-text-muted: #5F6D78;
  --color-border: #E4E9ED;
  --color-success: #287A4B;
  --color-danger: #B83232;

  /* Tipografia */
  --font-body: "Nunito Sans", Arial, sans-serif;
  --font-display: "Baloo 2", "Nunito Sans", sans-serif;
  --text-xs: 0.75rem;
  --text-sm: 0.875rem;
  --text-base: 1rem;
  --text-lg: 1.25rem;
  --text-xl: 1.5rem;
  --text-2xl: 2rem;
  --text-3xl: 2.5rem;

  /* Espaçamento */
  --space-1: 0.25rem;
  --space-2: 0.5rem;
  --space-3: 0.75rem;
  --space-4: 1rem;
  --space-6: 1.5rem;
  --space-8: 2rem;
  --space-12: 3rem;
  --space-16: 4rem;

  /* Forma e layout */
  --radius-field: 0.5rem;
  --radius-card: 0.875rem;
  --radius-pill: 999px;
  --content-max: 75rem;
  --shadow-floating: 0 8px 24px rgb(36 52 67 / 12%);
}
```
