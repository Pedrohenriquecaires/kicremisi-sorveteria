import { Component, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CATALOG_GROUPS, CatalogGroup } from '../catalog-data';

@Component({
  selector: 'app-menu-page',
  imports: [RouterLink],
  templateUrl: './menu.html',
})
export class MenuPage {
  protected readonly selected = signal('Todos');
  protected readonly filters = ['Todos', ...CATALOG_GROUPS.map((category) => category.name)];
  protected readonly categories = CATALOG_GROUPS;

  protected visibleCategories(): CatalogGroup[] {
    return this.selected() === 'Todos' ? this.categories : this.categories.filter((category) => category.name === this.selected());
  }

  protected money(value: number): string {
    return value.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
  }
}
