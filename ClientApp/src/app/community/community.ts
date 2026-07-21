import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../shared/components/header/header';

interface Tip {
  category: string;
  title: string;
  excerpt: string;
  author: string;
  image: string;
}

@Component({
  selector: 'app-community',
  standalone: true,
  imports: [CommonModule, HeaderComponent],
  templateUrl: './community.html',
  styleUrl: './community.scss'
})
export class Community {
  tipsPerPage = 6;
  currentPage = 0;

  // TODO: cand ai backend, inlocuiesti array-ul asta cu raspunsul de la API (GET all)
  tips: Tip[] = [
    { category: 'Watering', title: 'Check the soil before you water', excerpt: 'Stick a finger two knuckles deep — if it feels moist, wait another day before watering again.', author: 'Elena M.', image: '/community-tips/tip-1.jpg' },
    { category: 'Light', title: 'Rotate your plants weekly', excerpt: 'A quarter turn each week keeps growth even, instead of leaning toward the light source.', author: 'Andrei P.', image: '/community-tips/tip-2.jpg' },
    { category: 'Soil', title: 'Refresh topsoil every spring', excerpt: 'Replacing the top inch of soil adds nutrients back without a full repot.', author: 'Ioana R.', image: '/community-tips/tip-3.jpg' },
    { category: 'Pests', title: 'Neem oil for early infestations', excerpt: 'A weekly spray of diluted neem oil keeps most common pests from taking hold.', author: 'Mihai D.', image: '/community-tips/tip-4.jpg' },
    { category: 'Propagation', title: 'Root cuttings in water first', excerpt: 'Many houseplants root faster in a jar of water before moving to soil.', author: 'Carmen S.', image: '/community-tips/tip-5.jpg' },
    { category: 'Seasonal', title: 'Ease off feeding in winter', excerpt: 'Most plants slow down in colder months — cut fertilizer to once a month or less.', author: 'Radu T.', image: '/community-tips/tip-6.jpg' },
    { category: 'Watering', title: 'Bottom-water thirsty plants', excerpt: 'Set the pot in a tray of water for 10 minutes so roots pull up exactly what they need.', author: 'Diana V.', image: '/community-tips/tip-7.jpg' },
    { category: 'Tools', title: 'Sharpen shears before pruning', excerpt: 'A clean cut heals faster than a torn one — sharpen blades every few uses.', author: 'George F.', image: '/community-tips/tip-8.jpg' },
    { category: 'Indoor', title: 'Group plants for humidity', excerpt: 'Clustering pots together raises local humidity, which most tropical plants love.', author: 'Larisa N.', image: '/community-tips/tip-9.jpg' },
    { category: 'Outdoor', title: 'Mulch to lock in moisture', excerpt: 'A 2-inch layer of mulch cuts down watering frequency significantly in summer.', author: 'Bogdan C.', image: '/community-tips/tip-10.jpg' },
    { category: 'Pests', title: 'Yellow sticky traps for gnats', excerpt: 'Cheap and effective — hang a few near soil level to catch fungus gnats early.', author: 'Alina B.', image: '/community-tips/tip-11.jpg' },
    { category: 'Soil', title: 'Test drainage before planting', excerpt: 'Pour water into an empty pot — if it takes over 5 seconds to drain, add perlite.', author: 'Vlad S.', image: '/community-tips/tip-12.jpg' },
    { category: 'Light', title: 'East windows suit most plants', excerpt: 'Gentle morning sun works for a wider range of species than harsh south light.', author: 'Teodora M.', image: '/community-tips/tip-13.jpg' },
    { category: 'Propagation', title: 'Use rooting hormone on woody stems', excerpt: 'Cuttings from woody plants root faster and more reliably with a dip in hormone powder.', author: 'Sergiu L.', image: '/community-tips/tip-14.jpg' },
    { category: 'Seasonal', title: 'Bring tender plants in before frost', excerpt: 'Check the forecast — most tropicals suffer damage below 10°C overnight.', author: 'Oana P.', image: '/community-tips/tip-15.jpg' },
    { category: 'Tools', title: 'Clean pots between uses', excerpt: 'A quick scrub with diluted vinegar prevents disease carrying over to new plants.', author: 'Cristian A.', image: '/community-tips/tip-16.jpg' },
    { category: 'Indoor', title: 'Wipe leaves to help photosynthesis', excerpt: 'Dust blocks light absorption — a damp cloth once a month keeps leaves working efficiently.', author: 'Simona R.', image: '/community-tips/tip-17.jpg' },
    { category: 'Outdoor', title: 'Water early morning, not midday', excerpt: 'Less evaporation loss and less risk of leaf scorch from droplets in direct sun.', author: 'Florin D.', image: '/community-tips/tip-18.jpg' },
    { category: 'Watering', title: 'Yellow leaves often mean overwatering', excerpt: 'Before adding more water, check if the soil is already damp — overwatering mimics thirst symptoms.', author: 'Ana K.', image: '/community-tips/tip-19.jpg' },
    { category: 'Soil', title: 'Repot when roots circle the pot', excerpt: 'Rootbound plants stop absorbing nutrients well — size up the pot by 2 inches.', author: 'Paul I.', image: '/community-tips/tip-20.jpg' },
  ];

  get totalPages(): number {
    return Math.ceil(this.tips.length / this.tipsPerPage);
  }

  get pagedTips(): Tip[] {
    const start = this.currentPage * this.tipsPerPage;
    return this.tips.slice(start, start + this.tipsPerPage);
  }

  get isFirstPage(): boolean {
    return this.currentPage === 0;
  }

  get isLastPage(): boolean {
    return this.currentPage === this.totalPages - 1;
  }

  prevPage(): void {
    if (!this.isFirstPage) this.currentPage--;
  }

  nextPage(): void {
    if (!this.isLastPage) this.currentPage++;
  }

  goToPage(page: number): void {
    this.currentPage = page;
  }
}