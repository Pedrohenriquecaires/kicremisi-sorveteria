import { Component } from '@angular/core';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';

type StoreUnit = { name: string; subtitle: string; address: string; phone: string; hours: string; ifoodUrl: string };

@Component({
  selector: 'app-units-page',
  templateUrl: './units.html',
})
export class UnitsPage {
  protected readonly units: StoreUnit[] = [
    { name: 'Matriz', subtitle: 'Nossa casa principal', address: 'Rua Professora Maria Yone Junqueira, 181 - Parque da Represa, Jundiaí - SP', phone: '(11) 99722-9046', hours: 'Das 8h às 17h · segunda a sábado', ifoodUrl: '' },
    { name: 'Filial', subtitle: 'Mais pertinho de você', address: 'Vila Rita, Itatiba - SP, 13253-140 - Sorveteria KI Cremoso', phone: '(11) 99722-9046', hours: 'Das 8h às 17h · segunda a domingo', ifoodUrl: '' },
  ];

  constructor(private readonly sanitizer: DomSanitizer) {}

  protected mapUrl(address: string): SafeResourceUrl {
    const url = `https://maps.google.com/maps?q=${encodeURIComponent(address)}&output=embed`;
    return this.sanitizer.bypassSecurityTrustResourceUrl(url);
  }

  protected directionsUrl(address: string): string {
    return `https://www.google.com/maps/dir/?api=1&destination=${encodeURIComponent(address)}`;
  }
}
