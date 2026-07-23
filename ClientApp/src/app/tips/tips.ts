import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, Router } from '@angular/router';
import { MatMenuModule } from '@angular/material/menu';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { HeaderComponent } from '../shared/components/header/header';
import { TipService } from '../../services/tips.service';
import { TipWithPlantModel } from '../../models';
import { ProfilePictures } from '../../shared/enums/profile-picture.enum';
import { FormsModule } from '@angular/forms';
import { ImageService } from '../../services/images.service';
import { UsersService } from '../../services/users.service';

interface PremadeTip {
  theme: string;
  image: string;
  tip: string;
  flipped: boolean;
}

interface UserTip extends TipWithPlantModel {
  imageUrl: string;
  username?: string;
  profilePicture?: string;
}

@Component({
  selector: 'app-tips',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatMenuModule,
    MatButtonModule,
    MatIconModule,
    HeaderComponent,
    FormsModule,
  ],
  templateUrl: './tips.html',
  styleUrls: ['./tips.scss'],
})
export class TipsComponent implements OnInit {
  private readonly apiBaseUrl = 'https://localhost:7294';
  placeholderImage =
    'https://plus.unsplash.com/premium_vector-1754386399250-e1add8d169e1?w=600&auto=format&fit=crop&q=60&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1yZWxhdGVkfDkxfHx8ZW58MHx8fHx8';

  constructor(
    private router: Router,
    private tipsService: TipService,
    private imageService: ImageService,
    private userService: UsersService,
    private cdr: ChangeDetectorRef,
  ) {}

  premadeTips: PremadeTip[] = [
    {
      theme: 'Watering',
      image: 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=600&q=80',
      tip: 'Water your plants early in the morning to reduce evaporation and prevent fungal growth.',
      flipped: false,
    },
    {
      theme: 'Sunlight',
      image: 'https://images.unsplash.com/photo-1466781783364-36c955e42a7f?w=600&q=80',
      tip: 'Most vegetables need at least 6 hours of direct sunlight per day to thrive.',
      flipped: false,
    },
    {
      theme: 'Soil',
      image: 'https://images.unsplash.com/photo-1585320806297-9794b3e4eeae?w=600&q=80',
      tip: 'Test your soil pH regularly. Most plants prefer a slightly acidic to neutral range.',
      flipped: false,
    },
    {
      theme: 'Pruning',
      image: 'https://images.unsplash.com/photo-1523348837708-15d4a09cfac2?w=600&q=80',
      tip: 'Prune dead or diseased branches to encourage healthy new growth.',
      flipped: false,
    },
    {
      theme: 'Composting',
      image: 'https://images.unsplash.com/photo-1591857177580-dc82b9ac4e1e?w=600&q=80',
      tip: 'Add kitchen scraps and dry leaves to your compost for nutrient-rich soil.',
      flipped: false,
    },
    {
      theme: 'Pests',
      image: 'https://images.unsplash.com/photo-1490750967868-88aa4486c946?w=600&q=80',
      tip: 'Introduce ladybugs to naturally control aphids without chemicals.',
      flipped: false,
    },
    {
      theme: 'Seeds',
      image: 'https://images.unsplash.com/photo-1462530260150-162092dbf011?w=600&q=80',
      tip: 'Start seeds indoors a few weeks before the last frost for an early harvest.',
      flipped: false,
    },
    {
      theme: 'Mulching',
      image: 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=600&q=80',
      tip: 'Apply mulch around plants to retain moisture and suppress weeds.',
      flipped: false,
    },
    {
      theme: 'Fertilizing',
      image: 'https://images.unsplash.com/photo-1466781783364-36c955e42a7f?w=600&q=80',
      tip: 'Use organic fertilizers to feed your plants and improve soil health over time.',
      flipped: false,
    },
    {
      theme: 'Watering Cans',
      image: 'https://images.unsplash.com/photo-1524055988636-436cfa46e59e?w=600&q=80',
      tip: 'Deep, infrequent watering encourages stronger, deeper root systems.',
      flipped: false,
    },
  ];

  userTips: UserTip[] = [];
  isPaused = false;
  searchTerm = '';

  ngOnInit(): void {
    this.loadAllTips();
  }

  private loadAllTips(): void {
    this.tipsService.getAll().subscribe({
      next: (tips) => this.enrichAndSetTips(tips),
      error: (err) => console.error('Eroare la încărcarea tips', err),
    });
  }

  onSearch(): void {
    const keyword = this.searchTerm.trim();

    if (!keyword) {
      this.loadAllTips();
      return;
    }

    this.tipsService.searchByKeyword(keyword).subscribe({
      next: (results) => this.enrichAndSetTips(results),
      error: (err) => {
        console.error('Eroare la căutare', err);
      },
    });
  }

  private enrichAndSetTips(tips: TipWithPlantModel[]): void {
    const sortedTips = [...tips].sort((a, b) => {
      // Înlocuiește `createdAt` cu numele exact al proprietății din TipModel (ex: a.date, a.createdDate etc.)
      const dateA = new Date(a.date || 0).getTime();
      const dateB = new Date(b.date || 0).getTime();
      return dateB - dateA; // Ordine descrescătoare
    });
    this.userTips = sortedTips.map((tip) => ({
      ...tip,
      imageUrl: this.placeholderImage,
      username: tip.user?.username ?? 'Loading...',
      profilePicture: this.resolveProfilePicture(tip.user?.profilePicture ?? (tip.user as any)?.picture),
    }));

    this.cdr.detectChanges();

    this.userTips.forEach((tip) => {
      const imgId = tip.idImage || (tip as any).imageId;
      if (imgId) {
        this.imageService.getImageById(imgId).subscribe({
          next: (img) => {
            if (img?.filePath) {
              const cleanPath = img.filePath.replace(/\\/g, '/');
              const formattedPath = cleanPath.startsWith('/') ? cleanPath : `/${cleanPath}`;
              tip.imageUrl = `${this.apiBaseUrl}${formattedPath}`;
              this.cdr.detectChanges();
            }
          },
        });
      }

      const userId = tip.idUser || (tip as any).userId;
      if (userId && !tip.user) {
        this.userService.getUserById(userId).subscribe({
          next: (user) => {
            tip.username = user.username || 'Anonymous';
            tip.profilePicture = this.resolveProfilePicture(user.profilePicture ?? (user as any).picture);
            this.cdr.detectChanges();
          },
          error: () => {
            tip.username = 'Anonymous';
            tip.profilePicture = '/profile-pictures/1.png';
            this.cdr.detectChanges();
          }
        });
      }
    });
  }

  private resolveProfilePicture(profilePicture: unknown): string {
    if (profilePicture == null) {
      return '/profile-pictures/1.png';
    }

    if (typeof profilePicture === 'object') {
      if ('picture' in (profilePicture as any)) {
        return this.resolveProfilePicture((profilePicture as any).picture);
      }
      if ('profilePicture' in (profilePicture as any)) {
        return this.resolveProfilePicture((profilePicture as any).profilePicture);
      }
    }

    const value = String(profilePicture);
    const pictures = Object.values(ProfilePictures) as string[];

    if (/^\d+$/.test(value)) {
      const index = parseInt(value, 10);
      return pictures[index] ?? '/profile-pictures/1.png';
    }

    if (pictures.includes(value)) {
      return value;
    }

    const enumValue = (ProfilePictures as Record<string, string>)[value];
    if (enumValue) {
      return enumValue;
    }

    if (value.startsWith('/profile-pictures/')) {
      return value;
    }

    return '/profile-pictures/1.png';
  }

  flipCard(tip: PremadeTip): void {
    tip.flipped = !tip.flipped;
    this.isPaused = this.premadeTips.some((t) => t.flipped);
  }

  get loopedTips(): PremadeTip[] {
    return [...this.premadeTips, ...this.premadeTips];
  }

  addTip(): void {
    this.router.navigate(['/create-tip']);
  }

  filterTips(): void {
    //trebuie de facut un page nou cred? 
    //this.router.navigate(['/filter-tips']);
  }
}
