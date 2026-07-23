import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { HeaderComponent } from '../shared/components/header/header';
import { TipService } from '../../services/tips.service';
import { TipModel, TipWithPlantModel } from '../../models';
import { UserModel } from '../../models/user.model.interface';
import { ImageService } from '../../services/images.service';
import { UsersService } from '../../services/users.service';
import { ProfilePictures } from '../../shared/enums/profile-picture.enum';

interface Tip extends TipWithPlantModel {
  imageUrl: string;
  username?: string;
  profilePicture?: string;
}

@Component({
  selector: 'app-community',
  standalone: true,
  imports: [CommonModule, RouterLink, HeaderComponent],
  templateUrl: './community.html',
  styleUrls: ['./community.scss']
})
export class Community implements OnInit {
  
  placeholderImage = 'https://plus.unsplash.com/premium_vector-1754386399250-e1add8d169e1?w=600&auto=format&fit=crop&q=60&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1yZWxhdGVkfDkxfHx8ZW58MHx8fHx8';

  private readonly apiBaseUrl = 'https://localhost:7294';
  tipsPerPage = 6;
  currentPage = 0;
  userTips: Tip[] = [];

  constructor(
    private tipService: TipService,
    private cdr: ChangeDetectorRef,
    private imageService: ImageService,
    private userService: UsersService
  ) {}

  ngOnInit(): void {
    this.loadAllTips();
  }

  private loadAllTips(): void {
    this.tipService.getAll().subscribe({
      next: (tips) => this.enrichAndSetTips(tips),
      error: (err) => console.error('Eroare la încărcarea tips', err),
    });
  }

  private enrichAndSetTips(tips: TipWithPlantModel[]): void {
    const sortedTips = [...tips].sort((a, b) => {
      const dateA = new Date(a.date || 0).getTime();
      const dateB = new Date(b.date || 0).getTime();
      return dateB - dateA;
    });

    this.userTips = sortedTips.map((tip) => ({
      ...tip,
      imageUrl: this.placeholderImage,
      username: tip.user?.username ?? 'Loading...',
      profilePicture: this.resolveProfilePicture(tip.user),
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
    if (!this.isFirstPage) {
      this.currentPage--;
    }
  }

  nextPage(): void {
    if (!this.isLastPage) {
      this.currentPage++;
    }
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