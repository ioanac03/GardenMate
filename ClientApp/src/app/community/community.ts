import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { HeaderComponent } from '../shared/components/header/header';
import { TipService } from '../../services/tips.service';
import { TipModel } from '../../models';
import { ImageService } from '../../services/images.service';
import { UsersService } from '../../services/users.service';

interface Tip extends TipModel {
  imageUrl: string;
  username?: string;
}

@Component({
  selector: 'app-community',
  standalone: true,
  imports: [CommonModule, RouterLink, HeaderComponent],
  templateUrl: './community.html',
  styleUrl: './community.scss'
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

  private enrichAndSetTips(tips: TipModel[]): void {
    const sortedTips = [...tips].sort((a, b) => {
      const dateA = new Date(a.date || 0).getTime();
      const dateB = new Date(b.date || 0).getTime();
      return dateB - dateA;
    });

    this.userTips = sortedTips.map((tip) => ({
      ...tip,
      imageUrl: this.placeholderImage,
      username: 'Loading...',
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
      if (userId) {
        this.userService.getUsernameById(userId).subscribe({
          next: (username) => {
            tip.username = username;
            this.cdr.detectChanges();
          },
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
}