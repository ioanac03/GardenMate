import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, Inject } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import {
  MAT_DIALOG_DATA,
  MatDialog,
  MatDialogModule,
  MatDialogRef
} from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';

import { TipCreateModel, TipWithPlantModel } from '../../models';
import { PlantModel } from '../../models/plant.interface';
import { ImageModel } from '../../models';
import { AuthService } from '../../services/auth.service';
import { ImageService } from '../../services/images.service';
import { TipService } from '../../services/tips.service';
import { UsersService } from '../../services/users.service';
import { CategoryType } from '../../shared/enums/category-type.enum';
import { SeasonType } from '../../shared/enums/seasson-type.enum';
import { GalleryModal } from '../shared/components/gallery-modal/gallery-modal';
import { SelectPlantDialogComponent } from '../shared/components/select-plant-dialog/select-plant-dialog';

export interface EditTipDialogData {
  tip: TipWithPlantModel;
}

export function noWhitespaceValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;

    if (value === null || value === undefined || value === '') {
      return null;
    }

    return typeof value === 'string' && value.trim().length === 0
      ? { whitespace: true }
      : null;
  };
}

@Component({
  selector: 'app-edit-tip-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatIconModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule
  ],
  templateUrl: './edit-tip-dialog.html',
  styleUrl: './edit-tip-dialog.scss'
})
export class EditTipDialog {
  tipForm!: FormGroup;

  plants: PlantModel[] = [];
  userImages: ImageModel[] = [];

  imagePreviewUrl: string | null = null;
  selectedImageId: string | null = null;
  selectedFile: File | null = null;

  errorMessage: string | null = null;

  private readonly apiBaseUrl = 'https://localhost:7294';
  private readonly originalDate: string;
  private readonly originalUserId: string;

  constructor(
    private readonly cdr: ChangeDetectorRef,
    private readonly fb: FormBuilder,
    private readonly usersService: UsersService,
    private readonly authService: AuthService,
    private readonly tipsService: TipService,
    private readonly imageService: ImageService,
    private readonly dialog: MatDialog,
    private readonly dialogRef: MatDialogRef<EditTipDialog>,
    @Inject(MAT_DIALOG_DATA) public data: EditTipDialogData
  ) {
    this.originalDate = this.data.tip.date;
    this.originalUserId = this.data.tip.idUser;
  }

  ngOnInit(): void {
    this.buildForm();
    this.loadUserInfo();
  }

  private buildForm(): void {
    const tip = this.data.tip;

    this.tipForm = this.fb.group({
      plantId: [tip.idPlant, Validators.required],
      title: [tip.title, [Validators.required, Validators.maxLength(100)]],
      category: [CategoryType[tip.category], Validators.required],
      season: [SeasonType[tip.season], Validators.required],
      instructions: [tip.instructions, [Validators.required, Validators.maxLength(500)]],
      tools: [tip.tools ?? '', Validators.maxLength(1000)],
      bestTiming: [tip.bestTiming ?? '', Validators.maxLength(500)],
      commonMistakes: [tip.commonMistakes ?? '', Validators.maxLength(200)]
    });

    this.selectedImageId = tip.idImage ?? null;
    if (tip.idImage) {
      // presupunem că imaginea curentă e deja disponibilă în galerie; dacă vine doar path-ul, îl setăm direct
      this.imagePreviewUrl = null; // se va completa după ce încărcăm galeria de imagini a userului, mai jos
    }
  }

  private loadUserInfo(): void {
    const userId = this.authService.getUserId();
    if (!userId) {
      console.error('No user ID found.');
      return;
    }

    this.usersService.getUserById(userId).subscribe({
      next: (user) => {
        this.plants = user.plants ?? [];
        this.userImages = user.images ?? [];

        const currentImage = this.userImages.find((img) => img.id === this.selectedImageId);
        if (currentImage) {
          this.imagePreviewUrl = `${this.apiBaseUrl}${currentImage.filePath}`;
        }

        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error loading user info:', err);
      }
    });
  }

  onPlantSelected(plantId: string): void {
    this.tipForm.get('plantId')?.setValue(plantId);
  }

  onAddPhoto(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;

    const file = input.files[0];
    input.value = '';

    const userId = this.authService.getUserId();
    if (!userId) {
      console.error('Trebuie să fii autentificat pentru a adăuga o poză');
      return;
    }

    const dialogRef = this.dialog.open(SelectPlantDialogComponent, {
      width: '400px',
      data: { userId }
    });

    dialogRef.afterClosed().subscribe((plantId: string | undefined) => {
      if (!plantId) return;

      const formData = new FormData();
      formData.append('file', file);
      formData.append('userId', userId);
      formData.append('plantId', plantId);

      this.imageService.createImage(formData).subscribe({
        next: (savedImage) => {
          this.userImages.push(savedImage);
          this.selectedImageId = savedImage.id;
          this.imagePreviewUrl = `${this.apiBaseUrl}${savedImage.filePath}`;
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Eroare la adăugarea pozei', err);
        }
      });
    });
  }

  openGalleryModal(): void {
    const dialogRef = this.dialog.open(GalleryModal, {
      width: '600px',
      data: {
        images: this.userImages,
        baseUrl: this.apiBaseUrl
      }
    });

    dialogRef.afterClosed().subscribe((selectedImage: ImageModel | null) => {
      if (selectedImage) {
        this.selectedImageId = selectedImage.id;
        this.selectedFile = null;
        this.imagePreviewUrl = `${this.apiBaseUrl}${selectedImage.filePath}`;
        this.cdr.detectChanges();
      }
    });
  }

  cancel(): void {
    this.dialogRef.close(null);
  }

  onSubmit(): void {
    this.errorMessage = null;

    if (this.tipForm.invalid) {
      this.tipForm.markAllAsTouched();
      this.errorMessage = 'Complete all the mandatory fields';
      this.cdr.markForCheck();
      return;
    }

    if (!this.selectedImageId) {
      this.errorMessage = 'Select an image';
      this.cdr.markForCheck();
      return;
    }

    const formValue = this.tipForm.value;

    const payload: TipCreateModel = {
      idUser: this.originalUserId,
      idImage: this.selectedImageId,
      idPlant: formValue.plantId,
      title: formValue.title,
      category: CategoryType[formValue.category as keyof typeof CategoryType] as unknown as number,
      date: this.originalDate,
      season: SeasonType[formValue.season as keyof typeof SeasonType] as unknown as number,
      instructions: formValue.instructions,
      tools: formValue.tools,
      bestTiming: formValue.bestTiming,
      commonMistakes: formValue.commonMistakes
    };

    this.tipsService.updateTip(this.data.tip.id, payload).subscribe({
      next: () => {
        this.dialogRef.close(true);
      },
      error: (err) => {
        console.error('Eroare la actualizarea tip-ului:', err);
        this.errorMessage = 'A apărut o eroare la salvare. Încearcă din nou.';
        this.cdr.markForCheck();
      }
    });
  }
}