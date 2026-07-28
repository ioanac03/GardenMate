import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatMenuModule } from '@angular/material/menu';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { HeaderComponent } from '../shared/components/header/header';
import { PlantService } from '../../services/plants.service';
import { ImageService } from '../../services/images.service';
import { AuthService } from '../../services/auth.service';
import { UsersService } from '../../services/users.service';
import { PlantModel } from '../../models/plant.interface';
import { ImageModel } from '../../models/image.interface';
import { ConfirmDeleteModal } from '../shared/components/confirm-delete-modal/confirm-delete-modal';
import { MatDialog } from '@angular/material/dialog';
import { forkJoin } from 'rxjs';
import {
  RegionPickerDialog,
  ClimateRegion,
} from '../shared/components/region-picker-dialog/region-picker-dialog';
import { CareCalendarService } from '../../services/care-calendar.service';
import { WateringReminderService } from '../../services/watering-reminder.service';
import {
  WateringReminderDialog,
  WateringReminderResult,
} from '../shared/components/watering-reminder-dialog/watering-reminder-dialog';
const API_BASE_URL = 'https://localhost:7294';

@Component({
  selector: 'app-plant-details',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatMenuModule,
    MatButtonModule,
    MatIconModule,
    HeaderComponent,
  ],
  templateUrl: './plant-details.html',
  styleUrl: './plant-details.scss',
})
export class PlantDetailsComponent implements OnInit {
  plant: PlantModel | null = null;
  plantImageUrl = '';
  isEditing = false;
  isSaving = false;
  placeholderImage = 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=600&q=80';

  soilTypes = ['Clay', 'Silt', 'Peat', 'Chalk', 'Loam'];
  plantLocations = ['Indoor', 'Outdoor'];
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
  waterFrequencies = ['Daily', 'FourTimesAWeek', 'TwiceAWeek', 'Monthly'];
  difficulties = ['Easy', 'Medium', 'Hard'];

  editDraft = {
    name: '',
    plantType: '' as string,
    soilType: '' as string,
    plantingDate: '',
    tempMax: null as number | null,
    waterFrequency: '' as string,
    location: '' as string,
    difficulty: '' as string,
  };
  customPlantType = '';
  private userImages: ImageModel[] = [];
  selectedFile: File | null = null;
  imagePreviewUrl: string | null = null;
  selectedImageId: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private plantService: PlantService,
    private imageService: ImageService,
    private usersService: UsersService,
    public authService: AuthService,
    private dialog: MatDialog,
    private cdr: ChangeDetectorRef,
    private careCalendar: CareCalendarService,
    private reminderService: WateringReminderService,
  ) {}

  hasValue(val: any): boolean {
    return val !== undefined && val !== null && val !== '';
  }
  get lastWateredText(): string | null {
    if (!this.plant?.id) return null;

    const config = this.reminderService.getConfig(this.plant.id);
    if (!config?.lastWatered) return null;

    const last = new Date(config.lastWatered);
    const now = new Date();
    const diffDays = Math.floor((now.getTime() - last.getTime()) / (1000 * 60 * 60 * 24));

    if (diffDays <= 0) return 'today';
    if (diffDays === 1) return 'yesterday';
    return `${diffDays} days ago`;
  }

  openReminderDialog(): void {
    if (!this.plant?.id) return;

    const current = this.reminderService.getConfig(this.plant.id);

    const dialogRef = this.dialog.open(WateringReminderDialog, {
      width: '440px',
      data: {
        plantName: this.plant.name,
        currentInterval: current?.intervalDays ?? null,
        lastWatered: current?.lastWatered ?? null,
      },
    });

    dialogRef.afterClosed().subscribe((result: WateringReminderResult | null) => {
      if (!result || !this.plant?.id) return;

      if (result.action === 'save' && result.intervalDays) {
        this.reminderService.setInterval(this.plant.id, result.intervalDays);
      } else if (result.action === 'remove') {
        this.reminderService.removeConfig(this.plant.id);
      }
    });
  }
  generateCareCalendar(): void {
    if (!this.plant) return;

    const dialogRef = this.dialog.open(RegionPickerDialog, { width: '440px' });

    dialogRef.afterClosed().subscribe((region: ClimateRegion | null) => {
      if (region && this.plant) {
        const img =
          this.plantImageUrl && this.plantImageUrl !== this.placeholderImage
            ? this.plantImageUrl
            : undefined;

        this.careCalendar.generatePdf(this.plant, region);
      }
    });
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) return;
    this.loadPlant(id);
  }

  private loadPlant(plantId: string): void {
    this.plantService.getPlantById(plantId as any).subscribe({
      next: (plant: PlantModel) => {
        this.plant = plant;
        this.loadPlantImage(plant);
        this.cdr.detectChanges();
      },
      error: (err: any) => {
        console.error('Could not load plant:', err);
      },
    });
  }

  private loadPlantImage(plant: PlantModel): void {
    const userId = this.authService.getUserId();
    if (!userId) return;

    this.usersService.getUserById(userId).subscribe({
      next: (user: any) => {
        this.userImages = user.images ?? [];
        const img = this.userImages.find((i: ImageModel) => i.idPlant === plant.id);
        if (img) {
          const cleanPath = img.filePath.replace(/\\/g, '/');
          const formattedPath = cleanPath.startsWith('/') ? cleanPath : `/${cleanPath}`;
          this.plantImageUrl = `${API_BASE_URL}${formattedPath}`;
        } else {
          this.plantImageUrl = this.placeholderImage;
        }
        this.cdr.detectChanges();
      },
      error: () => {
        this.plantImageUrl = this.placeholderImage;
      },
    });
  }

  startEdit(): void {
    if (!this.plant) return;
    this.editDraft = {
      name: this.plant.name,
      plantType: String(this.plant.plantType ?? ''),
      soilType: String(this.plant.soilType ?? ''),
      plantingDate: this.plant.plantingDate,
      tempMax: this.plant.tempMax,
      waterFrequency: String(this.plant.waterFrequency ?? ''),
      location: String(this.plant.location ?? ''),
      difficulty: String(this.plant.difficulty ?? ''),
    };

    if (this.plant.plantType && !this.plantTypes.includes(String(this.plant.plantType))) {
      this.customPlantType = String(this.plant.plantType);
      this.editDraft.plantType = 'Other';
    } else {
      this.customPlantType = '';
    }

    this.selectedFile = null;
    this.selectedImageId = null;
    this.imagePreviewUrl =
      this.plantImageUrl && this.plantImageUrl !== this.placeholderImage
        ? this.plantImageUrl
        : null;

    this.isEditing = true;
  }

  cancelEdit(): void {
    this.isEditing = false;
  }

  saveEdit(): void {
    if (!this.plant || !this.editDraft.name.trim()) return;

    this.isSaving = true;

    const updated = {
      idUser: this.plant.idUser,
      name: this.editDraft.name.trim(),
      soilType: this.editDraft.soilType || this.plant.soilType,
      plantingDate: this.editDraft.plantingDate || this.plant.plantingDate,
      tempMax: this.editDraft.tempMax ?? this.plant.tempMax,
      waterFrequency: this.editDraft.waterFrequency || this.plant.waterFrequency,
      location: this.editDraft.location || this.plant.location,
      plantType:
        this.editDraft.plantType === 'Other'
          ? this.customPlantType.trim() || 'Other'
          : this.editDraft.plantType || this.plant.plantType,
      difficulty: this.editDraft.difficulty || this.plant.difficulty,
    };

    this.plantService.updatePlant(this.plant.id as any, updated as any).subscribe({
      next: (saved: any) => {
        this.plant = saved;
        this.isEditing = false;
        this.isSaving = false;
        this.cdr.detectChanges();
        this.router.navigate(['/my-account']);
      },
      error: (err: any) => {
        console.error('Could not update plant:', err);
        this.isSaving = false;
      },
    });
  }

  deletePlant(): void {
    if (!this.plant) return;

    const dialogRef = this.dialog.open(ConfirmDeleteModal, {
      width: '400px',
      data: { type: 'plant', name: this.plant.name },
    });

    dialogRef.afterClosed().subscribe((confirmed: boolean) => {
      if (confirmed) {
        const plantImages = this.userImages.filter((i: ImageModel) => i.idPlant === this.plant!.id);

        if (plantImages.length > 0) {
          const deleteRequests = plantImages.map((img: ImageModel) =>
            this.imageService.deleteImage(img.id as any),
          );

          forkJoin(deleteRequests).subscribe({
            next: () => {
              this.plantService.deletePlant(this.plant!.id).subscribe({
                next: () => this.router.navigate(['/my-account']),
                error: (err: any) => console.error('Could not delete plant:', err),
              });
            },
            error: (err: any) => console.error('Could not delete images:', err),
          });
        } else {
          this.plantService.deletePlant(this.plant!.id).subscribe({
            next: () => this.router.navigate(['/my-account']),
            error: (err: any) => console.error('Could not delete plant:', err),
          });
        }
      }
    });
  }
}
