import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { ORDER_GROUPS, CatalogGroup } from '../catalog-data';
import { environment } from '../../environments/environment';

type OrderProduct = CatalogGroup;

@Component({
  selector: 'app-order-page',
  imports: [FormsModule],
  templateUrl: './order.html',
})
export class OrderPage {
  protected readonly storeWhatsapp = '5511997229046';
  protected readonly pickupUnit = 'Matriz';
  protected readonly products: OrderProduct[] = ORDER_GROUPS;

  protected quantities: Record<string, number> = Object.fromEntries(this.products.map((product) => [product.id, 0]));
  protected allocations: Record<string, Record<string, number>> = Object.fromEntries(this.products.map((product) => [product.id, Object.fromEntries(product.flavors.map((flavor) => [flavor.name, 0]))]));
  protected customerName = '';
  protected customerNotes = '';
  protected flavorNotes = '';
  protected pickupDate = '';
  protected useCart = false;
  protected pickupTime = '';
  protected eventLocation = '';
  protected cartNotes = '';
  protected cartReturnDate = '';
  protected cartReturnTime = '';
  protected formError = '';
  protected confirmationOpen = false;

  constructor(private readonly http: HttpClient) {}

  protected get selectedProducts(): OrderProduct[] {
    return this.products.filter((product) => (this.quantities[product.id] ?? 0) > 0);
  }

  protected get minimumPickupDate(): string {
    return this.addDays(this.todayInSaoPaulo(), 7);
  }

  protected get total(): number {
    return this.selectedProducts.reduce((sum, product) => sum + this.subtotal(product), 0);
  }

  protected get popsicleQuantity(): number {
    return Number(this.quantities['picole'] || 0);
  }

  protected get canUseCart(): boolean {
    return this.popsicleQuantity >= 100;
  }

  protected get minimumCartReturnDate(): string {
    return this.pickupDate || this.minimumPickupDate;
  }

  protected get maximumCartReturnDate(): string {
    return this.pickupDate ? this.addDays(this.pickupDate, 5) : '';
  }

  protected get popsicleUnitPrice(): number {
    if (this.useCart) return this.popsicleQuantity >= 150 ? 1.8 : 2;
    return this.popsicleQuantity >= 100 ? 1.6 : 1.8;
  }

  protected setCartUse(value: boolean): void {
    if (value && !this.canUseCart) return;
    this.useCart = value;
    if (!value) {
      this.cartReturnDate = '';
      this.cartReturnTime = '';
    }
  }

  protected updatePopsicleQuantity(value: number | string): void {
    this.quantities['picole'] = Number(value || 0);
    if (!this.canUseCart && this.useCart) this.setCartUse(false);
  }

  protected selectedQuantity(product: OrderProduct): number {
    return Number(this.quantities[product.id] || 0);
  }

  protected flavorTotal(product: OrderProduct): number {
    return product.flavors.reduce((sum, flavor) => sum + Number(this.allocations[product.id]?.[flavor.name] || 0), 0);
  }

  protected quantityDifference(product: OrderProduct): number {
    return this.selectedQuantity(product) - this.flavorTotal(product);
  }

  protected unitPrice(product: OrderProduct): number {
    if (product.id === 'picole') return this.popsicleUnitPrice;
    if (product.wholesalePrice !== undefined && this.selectedQuantity(product) >= (product.minimum ?? Number.MAX_SAFE_INTEGER)) return product.wholesalePrice;
    return product.price;
  }

  protected subtotal(product: OrderProduct): number {
    return this.unitPrice(product) * this.selectedQuantity(product);
  }

  protected money(value: number): string {
    return value.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
  }

  protected dateLabel(value: string): string {
    return this.formatDate(value);
  }

  protected async validateAndOpenWhatsApp(): Promise<void> {
    this.formError = '';
    this.confirmationOpen = false;
    if (!this.selectedProducts.length) return this.fail('Adicione pelo menos um produto à encomenda.');
    if (!this.customerName.trim()) return this.fail('Informe seu nome completo.');
    if (!this.pickupDate) return this.fail('Escolha a data de retirada dos produtos.');
    if (this.daysBetween(this.todayInSaoPaulo(), this.pickupDate) < 7) return this.fail('A retirada precisa ser marcada com pelo menos 7 dias completos de antecedência. Escolha outra data.');
    if (this.useCart && this.popsicleQuantity < 100) return this.fail('Para levar o carrinho, é necessário encomendar pelo menos 100 picolés.');
    if (this.useCart && !this.cartReturnDate) return this.fail('Informe a data de devolução do carrinho.');
    if (this.useCart && !this.cartReturnTime) return this.fail('Informe o horário de devolução do carrinho.');
    if (this.useCart && (this.daysBetween(this.pickupDate, this.cartReturnDate) < 0 || this.daysBetween(this.pickupDate, this.cartReturnDate) > 5)) return this.fail('A devolução do carrinho deve acontecer entre a retirada e, no máximo, 5 dias depois.');

    for (const product of this.selectedProducts) {
      if (!Number.isInteger(this.selectedQuantity(product)) || this.selectedQuantity(product) < 1) return this.fail(`Confira a quantidade de ${product.name}.`);
      if (product.flavors.length && this.flavorTotal(product) !== this.selectedQuantity(product)) return this.fail(`Distribua a quantidade de ${product.name} entre os sabores. Foram selecionadas ${this.selectedQuantity(product)} unidade(s), mas distribuídas ${this.flavorTotal(product)}.`);
    }

    const whatsappWindow = window.open('', '_blank');
    if (!whatsappWindow) return this.fail('Permita a abertura de uma nova aba para continuar no WhatsApp.');
    try {
      const validation = await firstValueFrom(this.http.post<{ isValid: boolean; message: string }>(`${environment.apiBaseUrl}/api/orders/validate-pickup-date`, { pickupDate: this.pickupDate }));
      if (!validation.isValid) {
        whatsappWindow.close();
        return this.fail(validation.message);
      }
      const message = this.buildWhatsAppMessage();
      whatsappWindow.location.href = `https://wa.me/${this.storeWhatsapp}?text=${encodeURIComponent(message)}`;
      this.resetOrder();
      this.confirmationOpen = true;
    } catch {
      whatsappWindow.close();
      return this.fail('Não foi possível validar a data agora. Tente novamente em instantes ou entre em contato com a loja.');
    }
  }

  private buildWhatsAppMessage(): string {
    const lines = ['Olá! Gostaria de realizar uma encomenda.', '', 'DADOS DO CLIENTE:', `Nome: ${this.customerName.trim()}`, '', 'PRODUTOS:'];
    for (const product of this.selectedProducts) {
      const flavorList = product.flavors.filter((flavor) => Number(this.allocations[product.id]?.[flavor.name] || 0) > 0).map((flavor) => `${this.allocations[product.id][flavor.name]} ${flavor.name}`).join(', ');
      lines.push('', `${product.name}:`, `Quantidade: ${this.selectedQuantity(product)}`, `Sabores: ${flavorList || 'A confirmar com a loja'}`, `Preço unitário aplicado: ${this.money(this.unitPrice(product))}`, `Valor: ${this.money(this.subtotal(product))}`);
    }
    lines.push('', `TOTAL DOS PRODUTOS: ${this.money(this.total)}`);
    lines.push('', 'RETIRADA DA ENCOMENDA:', `Data: ${this.formatDate(this.pickupDate)}`, `Horário: ${this.pickupTime || 'A combinar'}`, 'Unidade: Matriz — Rua Professora Maria Yone Junqueira, 181, Parque da Represa, Jundiaí - SP', 'Pagamento dos produtos na hora da retirada.');
    if (this.useCart) {
      lines.push('', 'CARRINHO:', 'Deseja utilizar: Sim', `Retirada junto com os sorvetes em ${this.formatDate(this.pickupDate)}`, `Horário: o mesmo da retirada dos produtos (${this.pickupTime || 'a combinar'})`, `Devolução: ${this.formatDate(this.cartReturnDate)} às ${this.cartReturnTime}`, `Local do evento: ${this.eventLocation.trim() || 'Não informado'}`, 'Valor do carrinho: a confirmar.');
      if (this.cartNotes.trim()) lines.push(`Observações do carrinho: ${this.cartNotes.trim()}`);
    } else lines.push('', 'CARRINHO: Não.');
    if (this.flavorNotes.trim()) lines.push('', `OBSERVAÇÕES SOBRE SABORES: ${this.flavorNotes.trim()}`);
    if (this.customerNotes.trim()) lines.push('', `OBSERVAÇÕES: ${this.customerNotes.trim()}`);
    lines.push('', 'Aguardo a confirmação da disponibilidade e da encomenda. Obrigado!');
    return lines.join('\n');
  }

  private todayInSaoPaulo(): string {
    const parts = new Intl.DateTimeFormat('en-CA', { timeZone: 'America/Sao_Paulo', year: 'numeric', month: '2-digit', day: '2-digit' }).formatToParts(new Date());
    const values = Object.fromEntries(parts.map((part) => [part.type, part.value]));
    return `${values['year']}-${values['month']}-${values['day']}`;
  }

  private addDays(dateValue: string, days: number): string {
    if (!dateValue) return '';
    const date = new Date(`${dateValue}T12:00:00Z`);
    date.setUTCDate(date.getUTCDate() + days);
    return date.toISOString().slice(0, 10);
  }

  private daysBetween(start: string, end: string): number {
    if (!start || !end) return Number.NaN;
    return Math.round((Date.parse(`${end}T12:00:00Z`) - Date.parse(`${start}T12:00:00Z`)) / 86_400_000);
  }

  private formatDate(value: string): string {
    if (!value) return 'Não informada';
    const [year, month, day] = value.split('-');
    return `${day}/${month}/${year}`;
  }

  protected closeConfirmation(): void {
    this.confirmationOpen = false;
  }

  private resetOrder(): void {
    this.quantities = Object.fromEntries(this.products.map((product) => [product.id, 0]));
    this.allocations = Object.fromEntries(this.products.map((product) => [product.id, Object.fromEntries(product.flavors.map((flavor) => [flavor.name, 0]))]));
    this.customerName = '';
    this.customerNotes = '';
    this.flavorNotes = '';
    this.pickupDate = '';
    this.pickupTime = '';
    this.useCart = false;
    this.eventLocation = '';
    this.cartNotes = '';
    this.cartReturnDate = '';
    this.cartReturnTime = '';
    this.formError = '';
  }

  private fail(message: string): void {
    this.formError = message;
    document.querySelector('#order-errors')?.scrollIntoView({ behavior: 'smooth', block: 'center' });
  }
}
