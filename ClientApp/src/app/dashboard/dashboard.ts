import {
  Component,
  OnInit,
  OnDestroy,
  ChangeDetectorRef,
  ViewChild,
  inject,
  ElementRef,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { MatMenuModule } from '@angular/material/menu';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../services/auth.service';
import { HeaderComponent } from '../shared/components/header/header';
import { MatDialog } from '@angular/material/dialog';
import { SelectPlantDialogComponent } from '../shared/components/select-plant-dialog/select-plant-dialog';
import { ImageService } from '../../services/images.service';
import { UsersService } from '../../services/users.service';
import { ImageModel } from '../../models';
import { PlantService } from '../../services/plants.service';
import { PlantRequiredModal } from '../shared/components/plant-required-modal/plant-required-modal';

interface UserPhoto {
  image: string;
  username: string;
}

interface ActionCard {
  title: string;
  image: string;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, MatMenuModule, MatButtonModule, MatIconModule, HeaderComponent],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.scss'],
})
export class DashboardComponent implements OnInit, OnDestroy {
  sidebarOpen = false;
  isAuthenticated = true;
  username = 'Username';
  protected readonly authService = inject(AuthService);
  selectedFile: File | null = null;
  previewUrl: string | null = null;
  photoErrorMessage = '';

  private readonly maxFileSizeBytes = 5 * 1024 * 1024; // 5MB
  private readonly allowedTypes = ['image/jpeg', 'image/jpg', 'image/png'];

  constructor(
    private router: Router,
    private cdr: ChangeDetectorRef,
    private dialog: MatDialog,
    private imageService: ImageService,
    private userService: UsersService,
    private plantService: PlantService,
  ) {}

  @ViewChild('photoInput') photoInputRef!: ElementRef<HTMLInputElement>;

  onCardClick(action: ActionCard): void {
    if (action.title === 'Add a photo') {
      this.checkPlantsAndExecute(() => {
        this.photoInputRef.nativeElement.click();
      });
      return;
    }

    const routeMap: Record<string, string> = {
      'See tips': '/tips',
      'My garden': '/my-account',
      Community: '/community',
    };

    const route = routeMap[action.title];
    if (route) {
      this.router.navigate([route]);
    }
  }
  images: ImageModel[] = [];

  actions: ActionCard[] = [
    {
      title: 'See tips',
      image: 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=600&q=80',
    },
    {
      title: 'Add a photo',
      image: 'https://images.unsplash.com/photo-1466781783364-36c955e42a7f?w=600&q=80',
    },
    {
      title: 'My garden',
      image: 'https://images.unsplash.com/photo-1585320806297-9794b3e4eeae?w=600&q=80',
    },
    {
      title: 'Community',
      image: 'https://images.unsplash.com/photo-1490750967868-88aa4486c946?w=600&q=80',
    },
  ];

  photos: UserPhoto[] = [
    {
      image: 'https://images.unsplash.com/photo-1524055988636-436cfa46e59e?w=1600&q=80',
      username: ' ',
    },
    {
      image: 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=1600&q=80',
      username: ' ',
    },
    {
      image: 'https://images.unsplash.com/photo-1466781783364-36c955e42a7f?w=1600&q=80',
      username: ' ',
    },
  ];

  currentIndex = 0;
  private intervalId?: ReturnType<typeof setInterval>;

  private checkPlantsAndExecute(action: () => void): void {
    const userId = this.authService.getUserId();

    this.plantService.getAllPlants().subscribe({
      next: (plants) => {
        const userPlants = plants.filter((p: any) => p.idUser === userId);
        if (userPlants.length > 0) {
          action();
        } else {
          this.dialog.open(PlantRequiredModal, { width: '400px' });
        }
      },
      error: () => {
        this.dialog.open(PlantRequiredModal, { width: '400px' });
      },
    });
  }

  private startAutoSlide(): void {
    this.stopAutoSlide();
    this.intervalId = setInterval(() => {
      this.moveNext();
      this.cdr.detectChanges();
    }, 5000);
  }

  private stopAutoSlide(): void {
    if (this.intervalId) {
      clearInterval(this.intervalId);
      this.intervalId = undefined;
    }
  }

  ngOnInit(): void {
    this.loadImages();
    this.startAutoSlide();
  }

  ngOnDestroy(): void {
    this.stopAutoSlide();
    this.clearPreview();
  }

  private moveNext(): void {
    if (this.currentIndex < this.photos.length - 1) {
      this.currentIndex++;
    } else {
      this.currentIndex = 0;
    }
  }

  next(): void {
    this.stopAutoSlide();
    this.moveNext();
    this.startAutoSlide();
  }

  prev(): void {
    this.stopAutoSlide();
    if (this.currentIndex > 0) {
      this.currentIndex--;
    } else {
      this.currentIndex = this.photos.length - 1;
    }
    this.startAutoSlide();
  }

  goTo(index: number): void {
    this.currentIndex = index;
  }

  toggleSidebar(): void {
    this.sidebarOpen = !this.sidebarOpen;
  }

  private loadImages(): void {
    this.imageService.getAllImages().subscribe({
      next: (images) => {
        this.images = images;

        const lastThree = [...images]
          .sort((a, b) => new Date(b.uploadedAt).getTime() - new Date(a.uploadedAt).getTime())
          .slice(0, 5);

        if (lastThree.length === 0) {
          this.photos = [];
          this.currentIndex = 0;
          this.cdr.detectChanges();
          return;
        }
        this.photos = lastThree.map((img) => ({
          image: `https://localhost:7294${img.filePath}`,
          username: '...',
        }));
        this.currentIndex = 0;
        this.cdr.detectChanges();
        //usernames for the last three images
        lastThree.forEach((img, index) => {
          this.userService.getUsernameById(img.idUser).subscribe({
            next: (username) => {
              if (this.photos[index]) {
                this.photos[index].username = username;
                this.cdr.detectChanges();
              }
            },
            error: () => {
              if (this.photos[index]) {
                this.photos[index].username = 'Anonymous';
              }
            },
          });
        });
      },
      error: (err) => {
        console.error('Eroare la încărcarea imaginilor', err);
      },
    });
  }
  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;

    const file = input.files[0];
    input.value = '';

    this.photoErrorMessage = '';

    if (!this.allowedTypes.includes(file.type)) {
      this.photoErrorMessage =
        'Looks like this file isn’t supported. Please upload a JPG or PNG image.';
      return;
    }

    if (file.size > this.maxFileSizeBytes) {
      this.photoErrorMessage = 'This image is a bit too large. Please choose one under 5 MB.';
      return;
    }

    this.clearPreview();
    this.selectedFile = file;
    this.previewUrl = URL.createObjectURL(file);
  }

  removePhoto(): void {
    this.clearPreview();
  }

  replacePhoto(fileInput: HTMLInputElement): void {
    this.clearPreview();
    fileInput.click();
  }

  private clearPreview(): void {
    if (this.previewUrl) {
      URL.revokeObjectURL(this.previewUrl);
    }
    this.selectedFile = null;
    this.previewUrl = null;
    this.photoErrorMessage = '';
  }

  onSubmitPhoto(): void {
    if (!this.selectedFile) return;

    const userId = this.authService.getUserId();
    if (!userId) {
      this.photoErrorMessage = 'You must be logged in to add a photo.';
      return;
    }

    const dialogRef = this.dialog.open(SelectPlantDialogComponent, {
      width: '400px',
      data: { userId },
    });

    dialogRef.afterClosed().subscribe((plantId: string | undefined) => {
      if (!plantId) return;

      const formData = new FormData();
      formData.append('file', this.selectedFile!);
      formData.append('userId', userId);
      formData.append('plantId', plantId);

      this.imageService.createImage(formData).subscribe({
        next: (savedImage) => {
          console.log('Image saved successfully', savedImage);
          this.loadImages();
          this.clearPreview();
        },
        error: (err) => {
          console.error('Error adding photo', err);
          this.photoErrorMessage = 'Something went wrong while uploading the photo.';
        },
      });
    });
  }
  cancelPhotoError(): void {
    this.photoErrorMessage = '';
  }
}
