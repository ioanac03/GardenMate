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
import { PlantService } from '../../services/plants.service';
import { PlantRequiredModal } from '../shared/components/plant-required-modal/plant-required-modal';
import { MatDialog } from '@angular/material/dialog';

interface PremadeTip {
  theme: string;
  image: string;
  tip: string;
  flipped: boolean;
}

interface UserTip {
  id: string;
  idUser: string;
  idImage?: string | null;
  title: string;
  category: string | number;
  date: string;
  season: string | number;
  instructions: string;
  imageUrl: string;
  username?: string;
  profilePicture?: string;
  plantName: string;
  plantType: string | number;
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

  searchTerm = '';

  showFilters = false;
  filterCategory = '';
  filterSeason = '';
  filterPlantType = '';
  filterPlantName = '';
  plantNames: string[] = [];
  sortOrder: 'newest' | 'oldest' = 'newest';

  categories = [
    'Watering',
    'Pruning',
    'Fertilizing',
    'Planting',
    'Harvesting',
    ,
    'Repotting',
    'PestControl',
    'GeneralCare',
  ];
  seasons = ['Spring', 'Summer', 'Autumn', 'Winter'];
  plantTypes = [
    'Succulent',
    'Cactus',
    'Flower',
    'Vegetable',
    'Herb',
    'Tree',
    'Shrub',
    'Fern',
    'Vine',
    'Other',
  ];

  allUserTips: UserTip[] = [];
  userTips: UserTip[] = [];
  isPaused = false;

  constructor(
    private router: Router,
    private tipsService: TipService,
    private imageService: ImageService,
    private userService: UsersService,
    private cdr: ChangeDetectorRef,
    private dialog: MatDialog,
    private plantService: PlantService,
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

  get latestTips(): UserTip[] {
    return [...this.userTips].sort((a, b) => b.date.localeCompare(a.date)).slice(0, 3);
  }

  ngOnInit(): void {
    this.loadAllTips();
    this.loadPlantNames();
  }

  private loadPlantNames(): void {
    this.plantService.getAllPlants().subscribe({
      next: (plants) => {
        this.plantNames = [...new Set(plants.map((p: any) => p.name))].sort();
        this.cdr.detectChanges();
      },
    });
  }

  private loadAllTips(): void {
    this.tipsService.getAll().subscribe({
      next: (tips) => {
        this.userTips = tips.map((tip) => ({
          ...tip,
          imageUrl: this.placeholderImage,
          username: 'Loading...',
          profilePicture: this.resolveProfilePicture(tip.user),
          plantName: tip.plant?.name || '—',
          plantType: tip.plant?.plantType || '—',
        }));

        this.allUserTips = [...this.userTips];
        this.cdr.detectChanges();

        this.userTips.forEach((tip) => this.loadTipExtras(tip));
      },
    });
  }

  private loadTipExtras(tip: UserTip): void {
    const imgId = tip.idImage || (tip as any).imageId;
    if (imgId) {
      this.imageService.getImageById(imgId).subscribe({
        next: (img) => {
          if (img?.filePath) {
            const cleanPath = img.filePath.replace(/\\/g, '/');
            const formattedPath = cleanPath.startsWith('/') ? cleanPath : `/${cleanPath}`;
            tip.imageUrl = `${this.apiBaseUrl}${formattedPath}`;

            const allTip = this.allUserTips.find((t) => t.id === tip.id);
            if (allTip) allTip.imageUrl = tip.imageUrl;

            this.cdr.detectChanges();
          }
        },
      });
    }
    const userId = tip.idUser || (tip as any).userId;
    if (userId) {
      this.userService.getUserById(userId).subscribe({
        next: (user) => {
          tip.username = user.username || 'Anonymous';
          tip.profilePicture = this.resolveProfilePicture(user);

          const allTip = this.allUserTips.find((t) => t.id === tip.id);
          if (allTip) {
            allTip.username = tip.username;
            allTip.profilePicture = tip.profilePicture;
          }

          this.cdr.detectChanges();
        },
        error: () => {
          tip.username = 'Anonymous';
          tip.profilePicture = '/profile-pictures/1.png';
          this.cdr.detectChanges();
        },
      });
    }
  }

  toggleFilters(): void {
    this.showFilters = !this.showFilters;
  }

  applyFilters(): void {
    // daca filtrul de plant name e activ, ia din backend
    if (this.filterPlantName) {
      this.tipsService.getByPlantName(this.filterPlantName).subscribe({
        next: (tips) => {
          this.enrichAndSetTips(tips);
          // aplica restul filtrelor local pe rezultatul de la backend
          this.applyLocalFilters();
        },
        error: () => {
          this.userTips = [];
          this.cdr.detectChanges();
        },
      });
    } else {
      // fara plant name, filtreaza local din allUserTips
      this.userTips = [...this.allUserTips];
      this.applyLocalFilters();
    }
  }

  private applyLocalFilters(): void {
    let filtered = this.userTips.filter((tip) => {
      if (this.filterCategory && tip.category !== this.filterCategory) return false;
      if (this.filterSeason && tip.season !== this.filterSeason) return false;
      if (this.filterPlantType && tip.plantType !== this.filterPlantType) return false;
      return true;
    });

    filtered.sort((a, b) => {
      if (this.sortOrder === 'newest') {
        return b.date.localeCompare(a.date);
      } else {
        return a.date.localeCompare(b.date);
      }
    });

    this.userTips = filtered;
    this.cdr.detectChanges();
  }

  private resolveProfilePicture(profilePicture: unknown): string {
    if (profilePicture == null) {
      return '/profile-pictures/1.png';
    }

    if (typeof profilePicture === 'object') {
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

  clearFilters(): void {
    this.filterCategory = '';
    this.filterSeason = '';
    this.filterPlantType = '';
    this.filterPlantName = '';
    this.sortOrder = 'newest';
    this.userTips = [...this.allUserTips];
    this.userTips.sort((a, b) => b.date.localeCompare(a.date));
    this.cdr.detectChanges();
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

  private enrichAndSetTips(tips: any[]): void {
    const sortedTips = [...tips].sort((a, b) => {
      // Înlocuiește `createdAt` cu numele exact al proprietății din TipModel (ex: a.date, a.createdDate etc.)
      const dateA = new Date(a.date || 0).getTime();
      const dateB = new Date(b.date || 0).getTime();
      return dateB - dateA; // Ordine descrescătoare
    });
    this.userTips = sortedTips.map((tip) => ({
      ...tip,
      imageUrl: this.placeholderImage,
      username: 'Loading...',
      profilePicture: this.resolveProfilePicture(tip.user?.profilePicture),
      plantName: tip.plant?.name || '—',
      plantType: String(tip.plant?.plantType ?? '—'),
      category: String(tip.category),
      season: String(tip.season),
    }));
    this.cdr.detectChanges();

    // sortare by newest (default)
    this.userTips.sort((a, b) => b.date.localeCompare(a.date));
    this.allUserTips = [...this.userTips];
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
      if (userId) {
        this.userService.getUserById(userId).subscribe({
          next: (user) => {
            tip.username = user.username || 'Anonymous';
            tip.profilePicture = this.resolveProfilePicture(user);
            this.cdr.detectChanges();
          },
          error: () => {
            tip.username = 'Anonymous';
            tip.profilePicture = '/profile-pictures/1.png';
            this.cdr.detectChanges();
          },
        });
      }
    });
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
}
