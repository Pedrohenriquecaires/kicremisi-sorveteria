export type FlavorOption = { name: string; detail: string; filled?: boolean; base?: 'leite' | 'agua' };
export type CatalogGroup = {
  id: string;
  name: string;
  price: number;
  wholesalePrice?: number;
  minimum?: number;
  description: string;
  icon: string;
  flavors: FlavorOption[];
};

export const PICOLÉ_FLAVORS: FlavorOption[] = [
  // Picolés à base de leite
  { name: 'Chocolate', detail: 'O sabor clássico de chocolate.', base: 'leite' },
  { name: 'Morango', detail: 'Sabor frutado de morango.', base: 'leite' },
  { name: 'Nata', detail: 'Sabor suave de nata.', base: 'leite' },
  { name: 'Leite condensado', detail: 'Sabor cremoso de leite condensado.', base: 'leite' },
  { name: 'Coco branco', detail: 'Sabor delicado de coco branco.', base: 'leite' },
  { name: 'Coco queimado', detail: 'Sabor marcante de coco queimado.', base: 'leite' },
  { name: 'Blue ice', detail: 'Sabor Blue Ice.', base: 'leite' },
  { name: 'Chocolate branco', detail: 'Sabor de chocolate branco.', base: 'leite' },
  { name: 'Milho verde', detail: 'Sabor de milho verde.', base: 'leite' },
  { name: 'Amendoim', detail: 'Sabor de amendoim.', base: 'leite' },
  { name: 'Doce de leite', detail: 'Sabor de doce de leite.', base: 'leite' },
  // Picolés recheados
  { name: 'Limão suíço', detail: 'Picolé recheado.', filled: true },
  { name: 'Abacaxi ao vinho', detail: 'Picolé recheado.', filled: true },
  { name: 'Chiclete', detail: 'Picolé recheado.', filled: true },
  { name: 'Iogurte com amora', detail: 'Picolé recheado.', filled: true },
  { name: 'Mamão com cassis', detail: 'Picolé recheado.', filled: true },
  { name: 'Mousse de maracujá', detail: 'Picolé recheado.', filled: true },
  { name: 'Ninho trufado', detail: 'Picolé recheado.', filled: true },
  { name: 'Açaí com leite condensado', detail: 'Picolé recheado.', filled: true },
  // Picolés à base de água
  { name: 'Limão', detail: 'Sabor de limão.', base: 'agua' },
  { name: 'Groselha', detail: 'Sabor de groselha.', base: 'agua' },
  { name: 'Abacaxi', detail: 'Sabor de abacaxi.', base: 'agua' },
  { name: 'Uva', detail: 'Sabor de uva.', base: 'agua' },
  { name: 'Tangerina', detail: 'Sabor de tangerina.', base: 'agua' },
  { name: 'Maracujá', detail: 'Sabor de maracujá.', base: 'agua' },
];

export const CATALOG_GROUPS: CatalogGroup[] = [
  { id: 'picole', name: 'Picolé', price: 2.5, wholesalePrice: 1.8, minimum: 10, description: 'Tradicionais e recheados em uma categoria só. Misture os sabores para chegar ao preço de atacado.', icon: '🍓', flavors: PICOLÉ_FLAVORS },
  { id: 'skimo', name: 'Skimo', price: 5, wholesalePrice: 4, minimum: 10, description: 'Picolés Skimo em três versões; atacado a partir de 10 unidades.', icon: '🍫', flavors: [
    { name: 'Skimo tradicional', detail: 'Versão tradicional do Skimo.' },
    { name: 'Skimo branco', detail: 'Versão branca do Skimo.' },
    { name: 'Skimo tentação', detail: 'Versão Tentação do Skimo.' },
  ] },
  { id: 'copao', name: 'Copão', price: 8, wholesalePrice: 4.5, minimum: 10, description: 'Copão de 300 ml, com atacado a partir de 10 unidades.', icon: '🍨', flavors: [
    { name: 'Chocolate', detail: 'Sabor clássico de chocolate.' }, { name: 'Morango', detail: 'Sabor frutado de morango.' },
    { name: 'Flocos', detail: 'Sabor de flocos.' }, { name: 'Napolitano', detail: 'Combinação napolitana.' },
    { name: 'Milho', detail: 'Sabor de milho.' }, { name: 'Leite condensado', detail: 'Sabor de leite condensado.' },
    { name: 'Limão', detail: 'Sabor de limão.' }, { name: 'Laka', detail: 'Sabor Laka.' },
    { name: 'Coco branco', detail: 'Sabor delicado de coco branco.' },
  ] },
  { id: 'pote15', name: 'Pote 1,5L', price: 23, wholesalePrice: 19, minimum: 5, description: 'Potes para compartilhar em casa; atacado a partir de 5 unidades.', icon: '🍦', flavors: [
    { name: 'Chocolate', detail: 'Sabor clássico de chocolate.' }, { name: 'Morango', detail: 'Sabor frutado de morango.' },
    { name: 'Ninho trufado', detail: 'Sabor Ninho trufado.' }, { name: 'Napolitano', detail: 'Combinação napolitana.' },
    { name: 'Bosque Nevada', detail: 'Sabor Bosque Nevada.' }, { name: 'Flocos', detail: 'Sabor de flocos.' },
    { name: 'Coco', detail: 'Sabor de coco.' }, { name: 'Laka', detail: 'Sabor Laka.' },
    { name: 'Torta de limão', detail: 'Sabor de torta de limão.' }, { name: 'Iogurte com amora', detail: 'Sabor de iogurte com amora.' },
    { name: 'Abacaxi ao vinho', detail: 'Sabor de abacaxi ao vinho.' }, { name: 'Milho verde', detail: 'Sabor de milho verde.' },
  ] },
];

export const ORDER_GROUPS: CatalogGroup[] = [
  ...CATALOG_GROUPS,
  { id: 'box10', name: 'Caixa de sorvete 10L', price: 120, description: 'Caixa de 10 litros. Pagamento na retirada.', icon: '🍧', flavors: [
    { name: 'Flocos', detail: 'Sabor de flocos.' }, { name: 'Milho', detail: 'Sabor de milho.' },
    { name: 'Morango', detail: 'Sabor frutado de morango.' }, { name: 'Coco branco', detail: 'Sabor delicado de coco branco.' },
    { name: 'Bosque Nevada', detail: 'Sabor Bosque Nevada.' }, { name: 'Torta de limão', detail: 'Sabor de torta de limão.' },
    { name: 'Abacaxi ao vinho', detail: 'Sabor de abacaxi ao vinho.' }, { name: 'Ninho trufado', detail: 'Sabor Ninho trufado.' },
    { name: 'Pistache', detail: 'Sabor de pistache.' }, { name: 'Chocolate', detail: 'Sabor clássico de chocolate.' },
    { name: 'Laka', detail: 'Sabor Laka.' }, { name: 'Iogurte com amora', detail: 'Sabor de iogurte com amora.' },
  ] },
];
