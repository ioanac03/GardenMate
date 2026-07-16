import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink,Router  } from '@angular/router';
import { MatMenuModule } from '@angular/material/menu';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';



interface PremadeTip {
  theme: string;
  image: string;
  tip: string;
  flipped: boolean;
}

interface UserTip {
  id:number
  username: string;
  title: string;
  category: string;
  image: string;
}

@Component({
  selector: 'app-tips',
  standalone: true,
  imports: [CommonModule, RouterLink, MatMenuModule, MatButtonModule, MatIconModule ], 
  templateUrl: './tips.html',
  styleUrls: ['./tips.scss'],
})
export class TipsComponent  {
  sidebarOpen = false;
  isAuthenticated = true;
  username = 'Username';
  constructor(private router: Router) {}
  

  logout(): void {
    this.router.navigate(['/']);
  }
  
  

  premadeTips: PremadeTip[] = [
    { theme: 'Watering', image: 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=600&q=80', tip: 'Water your plants early in the morning to reduce evaporation and prevent fungal growth.', flipped: false },
    { theme: 'Sunlight', image: 'https://images.unsplash.com/photo-1466781783364-36c955e42a7f?w=600&q=80', tip: 'Most vegetables need at least 6 hours of direct sunlight per day to thrive.', flipped: false },
    { theme: 'Soil', image: 'https://images.unsplash.com/photo-1585320806297-9794b3e4eeae?w=600&q=80', tip: 'Test your soil pH regularly. Most plants prefer a slightly acidic to neutral range.', flipped: false },
    { theme: 'Pruning', image: 'https://images.unsplash.com/photo-1523348837708-15d4a09cfac2?w=600&q=80', tip: 'Prune dead or diseased branches to encourage healthy new growth.', flipped: false },
    { theme: 'Composting', image: 'https://images.unsplash.com/photo-1591857177580-dc82b9ac4e1e?w=600&q=80', tip: 'Add kitchen scraps and dry leaves to your compost for nutrient-rich soil.', flipped: false },
    { theme: 'Pests', image: 'https://images.unsplash.com/photo-1490750967868-88aa4486c946?w=600&q=80', tip: 'Introduce ladybugs to naturally control aphids without chemicals.', flipped: false },
    { theme: 'Seeds', image: 'https://images.unsplash.com/photo-1462530260150-162092dbf011?w=600&q=80', tip: 'Start seeds indoors a few weeks before the last frost for an early harvest.', flipped: false },
    { theme: 'Mulching', image: 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=600&q=80', tip: 'Apply mulch around plants to retain moisture and suppress weeds.', flipped: false },
    { theme: 'Fertilizing', image: 'https://images.unsplash.com/photo-1466781783364-36c955e42a7f?w=600&q=80', tip: 'Use organic fertilizers to feed your plants and improve soil health over time.', flipped: false },
    { theme: 'Watering Cans', image: 'https://images.unsplash.com/photo-1524055988636-436cfa46e59e?w=600&q=80', tip: 'Deep, infrequent watering encourages stronger, deeper root systems.', flipped: false },
  ];

  userTips: UserTip[] = [
    { id:1, username: 'Ana Popescu', title: 'How I saved my tomatoes', category: 'Vegetables', image: 'https://images.unsplash.com/photo-1592841200221-a6898f307baa?w=800&q=80' },
    { id:2,username: 'Mihai Ionescu', title: 'Rose care in summer', category: 'Flowers', image: 'https://images.unsplash.com/photo-1490750967868-88aa4486c946?w=800&q=80' },
  ];
  isPaused = false;

  flipCard(tip: PremadeTip): void {
    tip.flipped = !tip.flipped;
    this.isPaused = this.premadeTips.some(t => t.flipped);
  }
  get loopedTips(): PremadeTip[] {
    return [...this.premadeTips, ...this.premadeTips];
  }


  toggleSidebar(): void {
    this.sidebarOpen = !this.sidebarOpen;
  }
   addTip(): void {
   
    this.router.navigate(['/create-tip']);
  }
  
}