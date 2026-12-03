import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', loadComponent: () => import('./home/home').then((m) => m.HomePage), title: 'KI Cremoso | Um mundo de sabor' },
  { path: 'cardapio', loadComponent: () => import('./menu/menu').then((m) => m.MenuPage), title: 'Cardápio | KI Cremoso' },
  { path: 'unidades', loadComponent: () => import('./units/units').then((m) => m.UnitsPage), title: 'Nossas unidades | KI Cremoso' },
  { path: 'encomenda', loadComponent: () => import('./order/order').then((m) => m.OrderPage), title: 'Faça sua encomenda | KI Cremoso' },
  { path: '**', redirectTo: '' },
];
