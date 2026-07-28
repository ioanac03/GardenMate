import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { HeaderComponent } from '../shared/components/header/header';
import { TipService } from '../../services/tips.service';
import { TipModel, TipWithPlantModel } from '../../models';
import { UserModel } from '../../models/user.model.interface';
import { ImageService } from '../../services/images.service';
import { UsersService } from '../../services/users.service';
import { PlantService } from '../../services/plants.service';
import { ProfilePictures } from '../../shared/enums/profile-picture.enum';

interface Tip extends TipWithPlantModel {
  imageUrl: string;
  username?: string;
  plantName: string;
  plantType: string;
  profilePicture?: string;
}

@Component({
  selector: 'app-community',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, HeaderComponent],
  templateUrl: './community.html',
  styleUrls: ['./community.scss']
})
export class Community implements OnInit {

  placeholderImage = 'https://plus.unsplash.com/premium_vector-1754386399250-e1add8d169e1?w=600&auto=format&fit=crop&q=60';

  private readonly apiBaseUrl = 'https://localhost:7294';
  tipsPerPage = 6;
  currentPage = 0;

  userTips: Tip[] = [];
  allUserTips: Tip[] = [];

  searchTerm = '';
  showFilters = false;
  filterCategory = '';
  filterSeason = '';
  filterPlantType = '';
  filterPlantName = '';
  sortOrder: 'newest' | 'oldest' = 'newest';

  categories = ['Watering', 'Pruning', 'Fertilizing', 'Planting', 'Harvesting', 'Repotting','PestControl', 'GeneralCare'];
  seasons = ['Spring', 'Summer', 'Autumn', 'Winter'];
  plantTypes = ['Succulent', 'Cactus', 'Flower', 'Vegetable', 'Herb', 'Tree', 'Shrub', 'Fern', 'Vine', 'Other'];
  plantNames: string[] = [];

  constructor(
    private tipService: TipService,
    private cdr: ChangeDetectorRef,
    private imageService: ImageService,
    private userService: UsersService,
    private plantService: PlantService
  ) {}

  ngOnInit(): void {
    this.loadAllTips();
    this.loadPlantNames();
  }

  private loadPlantNames(): void {
    this.plantService.getAllPlants().subscribe({
      next: (plants) => {
        this.plantNames = [...new Set(plants.map((p: any) => p.name))].sort();
        this.cdr.detectChanges();
      }
    });
  }

  private loadAllTips(): void {
    this.tipService.getAll().subscribe({
      next: (tips) => this.enrichAndSetTips(tips),
      
       error: (err) => console.error('Error loading tips', err),
    });
  }

  private enrichAndSetTips(tips: any[]): void {
    this.userTips = tips.map((tip) => ({
      ...tip,
      imageUrl: this.placeholderImage,
      username: 'Loading...',
      profilePicture: this.resolveProfilePicture(tip.user),
      plantName: tip.plant?.name || '—',
      plantType: String(tip.plant?.plantType ?? '—'),
      category: String(tip.category),
      season: String(tip.season),
    }));

    this.userTips.sort((a, b) => b.date.localeCompare(a.date));
    this.allUserTips = [...this.userTips];
    this.cdr.detectChanges();

    this.userTips.forEach((tip) => this.loadTipExtras(tip));
  }

  private loadTipExtras(tip: Tip): void {
    const imgId = tip.idImage || (tip as any).imageId;
    if (imgId) {
      this.imageService.getImageById(imgId).subscribe({
        next: (img) => {
          if (img?.filePath) {
            const cleanPath = img.filePath.replace(/\\/g, '/');
            const formattedPath = cleanPath.startsWith('/') ? cleanPath : `/${cleanPath}`;
            tip.imageUrl = `${this.apiBaseUrl}${formattedPath}`;

            const allTip = this.allUserTips.find(t => t.id === tip.id);
            if (allTip) allTip.imageUrl = tip.imageUrl;
          }

          if (!tip.user && tip.idUser) {
            this.userService.getUserById(tip.idUser).subscribe({
              next: (user) => {
                tip.username = user.username || 'Anonymous';
                tip.profilePicture = this.resolveProfilePicture(user);
                this.cdr.detectChanges();
              },
              error: () => {
                tip.username = 'Anonymous';
                tip.profilePicture = '/profile-pictures/1.png';
                this.cdr.detectChanges();
              }
            });
          }
        }
      });
    }

    const userId = tip.idUser || (tip as any).userId;
    if (userId) {
      this.userService.getUsernameById(userId).subscribe({
        next: (username) => {
          tip.username = username;

          const allTip = this.allUserTips.find(t => t.id === tip.id);
          if (allTip) allTip.username = username;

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
    this.tipService.getByPlantName(this.filterPlantName).subscribe({
      next: (tips) => {
        this.enrichAndSetTips(tips);
        // aplica restul filtrelor local pe rezultatul de la backend
        this.applyLocalFilters();
      },
      error: () => {
        this.userTips = [];
        this.cdr.detectChanges();
      }
    });
  } else {
    // fara plant name, filtreaza local din allUserTips
    this.userTips = [...this.allUserTips];
    this.applyLocalFilters();
  }
}

private applyLocalFilters(): void {
  let filtered = this.userTips.filter(tip => {
    // tip fields may be numbers while filters are strings; compare as strings to avoid type mismatch
    if (this.filterCategory && String(tip.category) !== this.filterCategory) return false;
    if (this.filterSeason && String(tip.season) !== this.filterSeason) return false;
    if (this.filterPlantType && String(tip.plantType) !== this.filterPlantType) return false;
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
  this.currentPage = 0;
  this.cdr.detectChanges();
}

  clearFilters(): void {
  this.filterCategory = '';
  this.filterSeason = '';
  this.filterPlantType = '';
  this.filterPlantName = '';
  this.sortOrder = 'newest';
  this.searchTerm = '';
  this.loadAllTips();
}

  onSearch(): void {
    const keyword = this.searchTerm.trim();
    if (!keyword) {
      this.loadAllTips();
      this.currentPage = 0;
      this.cdr.detectChanges();
      return;
    }

    this.tipService.searchByKeyword(keyword).subscribe({
      next: (tips) => {
        this.enrichAndSetTips(tips);
        this.currentPage = 0;
      }
    });
  }

  get totalPages(): number {
    return Math.ceil(this.userTips.length / this.tipsPerPage);
  }

  get pagedTips(): Tip[] {
    const start = this.currentPage * this.tipsPerPage;
    return this.userTips.slice(start, start + this.tipsPerPage);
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

  private resolveProfilePicture(profilePicture: unknown): string {
    if (profilePicture == null) {
      return '/profile-pictures/1.png';
    }

    if (typeof profilePicture === 'object') {
      if (profilePicture && 'picture' in profilePicture) {
        return this.resolveProfilePicture((profilePicture as any).picture);
      }
      if (profilePicture && 'profilePicture' in profilePicture) {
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
}