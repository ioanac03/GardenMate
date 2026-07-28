import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { HeaderComponent } from '../shared/components/header/header';
import { UsersService } from '../../services/users.service';
import { TipService } from '../../services/tips.service';
import { PlantModel } from '../../models/plant.interface';
import { AuthService } from '../../services/auth.service';
import { ImageModel } from '../../models';
import { MatDialog } from '@angular/material/dialog';
import { GalleryModal } from '../shared/components/gallery-modal/gallery-modal';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ImageService } from '../../services/images.service';
import { PlantRequiredModal } from '../shared/components/plant-required-modal/plant-required-modal';
import { PlantService } from '../../services/plants.service';
import { SelectPlantDialogComponent } from '../shared/components/select-plant-dialog/select-plant-dialog';

@Component({
  selector: 'app-create-tip',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatMenuModule,
    MatButtonModule,
    MatIconModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule,
    HeaderComponent,
  ],
  templateUrl: './create-tip.html',
  styleUrl: './create-tip.scss',
})
export class CreateTip {
  imagePreviewUrl: string | null = null;
  selectedFile: File | null = null;
  plants: PlantModel[] = [];
  selectedPlantId: string | null = null;
  userImages: ImageModel[] = [];
  selectedImageId: string | null = null;
  errorMessage: string | null = null;
  tipForm!: FormGroup;
  
  readonly allowedTextRegex = /^[a-zA-Z0-9\s.,!?'""()\-]+$/;

  previewUrl: string | null = null;
  photoErrorMessage = '';

  private readonly maxFileSizeBytes = 5 * 1024 * 1024; // 5MB
  private readonly allowedTypes = ['image/jpeg', 'image/jpg', 'image/png'];
  private readonly apiBaseUrl = 'https://localhost:7294';

  constructor(
    private cdr: ChangeDetectorRef,
    private router: Router,
    private fb: FormBuilder,
    private usersService: UsersService,
    private authService: AuthService,
    private dialog: MatDialog,
    private tipsService: TipService,
    private imageService: ImageService,
    private plantService: PlantService
  ) {}

  ngOnInit(): void {
    this.buildForm();
    this.loadUserInfo();

    const userId = this.authService.getUserId();
    this.plantService.getAllPlants().subscribe({
      next: (plants) => {
        const userPlants = plants.filter((p: any) => p.idUser === userId);
        if (userPlants.length === 0) {
          setTimeout(() => {
            this.dialog.open(PlantRequiredModal, { width: '400px' });
          });
        }
      },
    });
  }

  
  private loadUserInfo(): void {
    const userId = this.authService.getUserId();
    if (!userId) {
      console.error('No user ID found in local storage.');
      return;
    }

    this.usersService.getUserById(userId).subscribe({
      next: (user) => {
        this.plants = user.plants ?? [];
        this.userImages = user.images ?? [];
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error loading user plants:', err);
      },
    });
  }

  onPlantSelected(plantId: string): void {
    this.selectedPlantId = plantId;
  }

  // --- Photo selection / preview / validation ---

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;

    const file = input.files[0];
    input.value = '';

    this.photoErrorMessage = '';

    if (!this.allowedTypes.includes(file.type)) {
      this.photoErrorMessage = 'Looks like this file isn\u2019t supported. Please upload a JPG or PNG image.';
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

  cancelPhotoError(): void {
    this.photoErrorMessage = '';
  }

  private clearPreview(): void {
    if (this.previewUrl) {
      URL.revokeObjectURL(this.previewUrl);
    }
    this.selectedFile = null;
    this.previewUrl = null;
    this.photoErrorMessage = '';
  }

  // --- Photo upload (now opens the plant selection dialog, like dashboard) ---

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
          this.selectedImageId = savedImage.id;
          this.imagePreviewUrl = `${this.apiBaseUrl}${savedImage.filePath}`;
          this.clearPreview();
          this.cdr.detectChanges();
        },
        error: (err) => {
          console.error('Error adding photo', err);
          this.photoErrorMessage = 'Something went wrong while uploading the photo.';
        },
      });
    });
  }

  openGalleryModal(): void {
    const dialogRef = this.dialog.open(GalleryModal, {
      width: '600px',
      data: {
        images: this.userImages,
        baseUrl: this.apiBaseUrl,
      },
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

  // --- Tip form ---

  private buildForm(): void {
    this.tipForm = this.fb.group({
      plantId: ['', Validators.required],
      title: [
        '',
        [
          Validators.required,
          Validators.maxLength(100),
          Validators.pattern(this.allowedTextRegex)
        ]
      ],
      category: ['', Validators.required],
      season: ['', Validators.required],
      instructions: [
        '',
        [
          Validators.required,
          Validators.maxLength(1000), 
          Validators.pattern(this.allowedTextRegex)
        ]
      ],
      tools: [
        '',
        [
          Validators.maxLength(500), 
          Validators.pattern(this.allowedTextRegex)
        ]
      ],
      bestTiming: [
        '',
        [
          Validators.maxLength(200),
          Validators.pattern(this.allowedTextRegex)
        ]
      ],
      commonMistakes: [
        '',
        [
          Validators.maxLength(1000), 
          Validators.pattern(this.allowedTextRegex)
        ]
      ],
    });
  }

  getErrorMessage(controlName: string): string | null {
    const control = this.tipForm.get(controlName);
    if (!control || !control.touched || !control.errors) {
      return null;
    }

    if (control.errors['required']) return 'This field is required.';
    if (control.errors['maxlength']) {
      const max = control.errors['maxlength'].requiredLength;
      return `Cannot exceed ${max} characters.`;
    }
    if (control.errors['pattern']) return 'Contains forbidden characters.';

    return null;
  }

onSubmit(): void {
  this.errorMessage = null;
  if (this.tipForm.invalid) {
    this.tipForm.markAllAsTouched();
    console.error('Form is invalid.');
    this.errorMessage = 'Please complete all required fields.';
    this.cdr.markForCheck();
    window.scrollTo({ top: 0, behavior: 'smooth' });
    return;
  }

  const userId = this.authService.getUserId();

  if (!userId) {
    console.error('No user ID found.');
    return;
  }

  if (!this.selectedImageId) {
    console.error('No image selected.');
    this.errorMessage = 'Please select an image for your tip.';
    this.cdr.markForCheck();
    return;
    }

  const formValue = this.tipForm.value;

  const payload = {
    idUser: userId,
    idImage: this.selectedImageId,
    idPlant: formValue.plantId,
    title: formValue.title,
    category: formValue.category,
    date: new Date().toISOString().split('T')[0],
    season: formValue.season,
    instructions: formValue.instructions,
    tools: formValue.tools,
    bestTiming: formValue.bestTiming,
    commonMistakes: formValue.commonMistakes,
  };

    this.tipsService.createTip(payload).subscribe({
      next: () => {
        console.log('Tip created successfully!');
        this.tipForm.reset();
        this.selectedImageId = null;
        this.imagePreviewUrl = null;
        this.router.navigate(['/tips']);
      },
      error: (err) => {
        console.error('Error creating tip:', err);
        this.errorMessage = 'Please try again.';
        this.cdr.markForCheck();
        window.scrollTo({ top: 0, behavior: 'smooth' });
      }
    });
  }
}