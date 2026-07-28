import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { switchMap } from 'rxjs';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatMenuModule } from '@angular/material/menu';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';
import { HeaderComponent } from '../shared/components/header/header';
import { GalleryModal } from '../shared/components/gallery-modal/gallery-modal';
import { UsersService } from '../../services/users.service';
import { AuthService } from '../../services/auth.service';
import { PlantService } from '../../services/plants.service';
import { ImageService } from '../../services/images.service';
import { PlantModel } from '../../models/plant.interface';
import { TipModel } from '../../models/tip.interface';
import { ImageModel } from '../../models/image.interface';
import { UserModel } from '../../models/user.model.interface';
import { ProfilePictures } from '../../shared/enums/profile-picture.enum';
import { PlantName } from '../../shared/enums/plant-name.enum';

const IMAGE_DOWNLOAD_URL = 'https://localhost:7294/api/Image/download';
const API_BASE_URL = 'https://localhost:7294';

@Component({
  selector: 'app-my-account',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatMenuModule,
    MatButtonModule,
    MatIconModule,
    HeaderComponent,
    RouterLink,
  ],
  templateUrl: './my-account.html',
  styleUrls: ['./my-account.scss'],
})
export class MyAccountComponent implements OnInit {
  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private usersService: UsersService,
    private authService: AuthService,
    private plantService: PlantService,
    private imageService: ImageService,
    private dialog: MatDialog,
    private cdr: ChangeDetectorRef,
  ) {}

  today = new Date().toISOString().split('T')[0];

  // profil

  username = '';
  email = '';
  memberSince = '';
  gardenName = 'My Garden';
  profileImage = '';
  editName = false;
  draftName = '';
  activeTab: 'garden' | 'tips' = 'garden';
  customPlantType = '';
  private currentUser: UserModel | null = null;

  flowers: PlantModel[] = [];
  tips: TipModel[] = [];
  userImages: ImageModel[] = [];

  plantNameOptions = Object.keys(PlantName).filter((key) => isNaN(Number(key))) as string[];
  filteredPlantNames: string[] = [];
  showNameSuggestions = false;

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

  showAddModal = false;
  newFlower = {
    name: '',
    plantType: '',
    soilType: '',
    plantingDate: '',
    tempMax: null as number | null,
    waterFrequency: '',
    location: '',
    difficulty: '',
  };

  selectedFile: File | null = null;
  imagePreviewUrl: string | null = null;
  selectedImageId: string | null = null;
  formErrors: Record<string, string> = {};

  // poza de profil
  showPicturePicker = false;
  availablePictures: string[] = Object.values(ProfilePictures);

  //lifecycle
  ngOnInit(): void {
    this.loadUserProfile();

    this.route.queryParams.subscribe((params) => {
      if (params['openModal'] === 'addPlant') {
        this.showAddModal = true;
        this.router.navigate([], { relativeTo: this.route, queryParams: {}, replaceUrl: true });
      }
    });
  }

  private loadUserProfile(): void {
    const userId = this.authService.getUserId();
    if (!userId) return;

    this.usersService.getUserById(userId).subscribe({
      next: (user: UserModel) => {
        this.currentUser = user;
        this.username = user.username;
        this.email = user.email;
        this.draftName = user.username;
        this.profileImage = this.loadProfilePicture();
        this.memberSince = this.loadMemberSince();

        this.flowers = user.plants ?? [];
        this.tips = user.tips ?? [];
        this.userImages = user.images ?? [];

        this.cdr.detectChanges();
      },
      error: (err: any) => {
        console.error('Could not load user profile:', err);
        this.username = this.authService.username() || 'Username';
        this.cdr.detectChanges();
      },
    });
  }

  getPlantImage(plant: PlantModel): string {
    const img = this.userImages.find((i: ImageModel) => i.idPlant === plant.id);
    if (img) {
      return `${API_BASE_URL}${img.filePath}`;
    }
    return 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=400&q=80';
  }

  getTipImage(tip: TipModel): string {
    if (tip.idImage) {
      const img = this.userImages.find((i: ImageModel) => i.id === tip.idImage);
      if (img) {
        return `${API_BASE_URL}${img.filePath}`;
      }
    }
    return 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=400&q=80';
  }

  private loadProfilePicture(): string {
    const stored = localStorage.getItem('profilePicture');
    if (!stored) {
      return this.availablePictures[0];
    }
    return this.availablePictures.includes(stored) ? stored : this.availablePictures[0];
  }

  private loadMemberSince(): string {
    const iso = localStorage.getItem('memberSince');
    if (iso) {
      const date = new Date(iso);
      const months = [
        'January',
        'February',
        'March',
        'April',
        'May',
        'June',
        'July',
        'August',
        'September',
        'October',
        'November',
        'December',
      ];
      return `${months[date.getMonth()]} ${date.getFullYear()}`;
    }
    return '';
  }

  /*changeProfilePicture(index: number): void {
    this.profileImage = this.availablePictures[index];
    localStorage.setItem('profilePicture', this.availablePictures[index]);
    this.showPicturePicker = false;
    this.cdr.detectChanges();
  }*/

  openAddModal(): void {
    this.showAddModal = true;
  }

  closeAddModal(): void {
    this.resetAndCloseModal();
  }

  onFlowerImage(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.selectedFile = input.files[0];
      this.selectedImageId = null;

      const reader = new FileReader();
      reader.onload = () => {
        this.imagePreviewUrl = reader.result as string;
      };
      reader.readAsDataURL(this.selectedFile);
    }
  }

  openGalleryModal(): void {
    const dialogRef = this.dialog.open(GalleryModal, {
      width: '600px',
      data: {
        images: this.userImages,
        baseUrl: API_BASE_URL,
      },
    });

    dialogRef.afterClosed().subscribe((selectedImage: ImageModel | null) => {
      if (selectedImage) {
        this.selectedImageId = selectedImage.id;
        this.selectedFile = null;
        this.imagePreviewUrl = `${API_BASE_URL}${selectedImage.filePath}`;
      }
    });
  }

  validateNewFlower(): boolean {
    this.formErrors = {};

    // Nume obligatoriu
    if (!this.newFlower.name || !this.newFlower.name.trim()) {
      this.formErrors['name'] = 'Name is required.';
    } else {
      const nameRegex = /^[a-zA-Z0-9_ -]+$/;
      if (!nameRegex.test(this.newFlower.name)) {
        this.formErrors['name'] =
          'Plants can only contain letters, numbers, spaces, underscore and dash.';
      } else if (this.newFlower.name.length > 50) {
        this.formErrors['name'] = 'Name cannot exceed 50 characters.';
      }
    }

    // Categorie (plantType) obligatorie
    if (!this.newFlower.plantType) {
      this.formErrors['plantType'] = 'Category is required.';
    } else if (this.newFlower.plantType === 'Other') {
      if (!this.customPlantType.trim()) {
        this.formErrors['customPlantTypeRequired'] = 'Please specify the plant type.';
      } else {
        const customTypeRegex = /^[a-zA-Z0-9_ -]+$/;
        if (!customTypeRegex.test(this.customPlantType)) {
          this.formErrors['customPlantTypeFormat'] =
            'Plant type can only contain letters, numbers, spaces, underscore and dash.';
        }
      }
    }

    // 3. Temperatura maximă (doar cifre și să fie mai mică decât 50, conform backend-ului .LessThan(50))
    if (this.newFlower.tempMax !== null && this.newFlower.tempMax !== undefined) {
      const numRegex = /^-?[0-9]+$/;
      if (!numRegex.test(this.newFlower.tempMax.toString())) {
        this.formErrors['tempMax'] = 'Temp Max must contain only numbers.';
      } else if (Number(this.newFlower.tempMax) >= 50) {
        this.formErrors['tempMax'] = 'Temp Max must be less than 50.';
      }
    }

    // Locație obligatorie
    if (!this.newFlower.location) {
      this.formErrors['location'] = 'Location is required.';
    }

    // Poză obligatorie (fie fișier nou încărcat, fie una aleasă din galerie)
    if (!this.selectedFile && !this.selectedImageId) {
      this.formErrors['image'] = 'A photo is required.';
    }

    // Planting date obligatorie + să nu fie din viitor
    if (!this.newFlower.plantingDate) {
      this.formErrors['plantingDate'] = 'Planting date is required.';
    } else {
      const selected = new Date(this.newFlower.plantingDate);
      const today = new Date();
      today.setHours(23, 59, 59, 999); // acceptă și ziua de azi
      if (selected > today) {
        this.formErrors['plantingDate'] = 'Planting date cannot be in the future.';
      }
    }

    return Object.keys(this.formErrors).length === 0;
  }

  saveFlower(): void {
    if (!this.validateNewFlower()) {
      this.cdr.detectChanges();
      return;
    }

    const userId = this.authService.getUserId();
    if (!userId) return;

    const plantName = this.newFlower.name.trim();

    const plant = {
      idUser: userId,
      name: plantName,
      soilType: this.newFlower.soilType || 'Clay',
      plantingDate: this.newFlower.plantingDate || new Date().toISOString().split('T')[0],
      tempMax: this.newFlower.tempMax ?? 25,
      waterFrequency: this.newFlower.waterFrequency || 'TwiceAWeek',
      location: this.newFlower.location || 'Outdoor',
      plantType:
        this.newFlower.plantType === 'Other'
          ? this.customPlantType.trim() || 'Other'
          : this.newFlower.plantType || 'Flower',
      difficulty: this.newFlower.difficulty || 'Easy',
    };

    this.plantService.createPlant(plant as any).subscribe({
      next: () => {
        this.usersService.getUserById(userId).subscribe({
          next: (user: UserModel) => {
            this.flowers = user.plants ?? [];
            this.userImages = user.images ?? [];
            this.tips = user.tips ?? [];

            if (this.selectedFile) {
              const newPlant = this.flowers.find((p: PlantModel) => p.name === plantName);
              if (newPlant && newPlant.id) {
                this.imageService.uploadImage(this.selectedFile!, userId, newPlant.id).subscribe({
                  next: () => {
                    console.log('image uploaded for plant:', newPlant.id);
                    this.loadUserProfile();
                    this.resetAndCloseModal();
                  },
                  error: (err: any) => {
                    console.error('Image upload failed:', err);
                    this.resetAndCloseModal();
                  },
                });
              } else {
                console.warn('Could not find newly created plant by name');
                this.resetAndCloseModal();
              }
            } else {
              this.resetAndCloseModal();
            }

            this.cdr.detectChanges();
          },
          error: () => {
            this.resetAndCloseModal();
          },
        });
      },
      error: (err: any) => {
        console.error('Could not save plant:', err);
      },
    });
  }

  onNameInput(): void {
    const query = this.newFlower.name.trim().toLowerCase();

    if (!query) {
      this.filteredPlantNames = [];
      this.showNameSuggestions = false;
      return;
    }

    this.filteredPlantNames = this.plantNameOptions.filter((name) =>
      name.toLowerCase().includes(query),
    );
    this.showNameSuggestions = true;
  }

  onNameFocus(): void {
    if (this.newFlower.name.trim()) {
      this.onNameInput();
    }
  }

  onNameBlur(): void {
    // small delay so the click on a suggestion registers before the list closes
    setTimeout(() => (this.showNameSuggestions = false), 150);
  }

  selectPlantName(name: string): void {
    this.newFlower.name = name;
    this.showNameSuggestions = false;
    this.filteredPlantNames = [];
  }

  private resetAndCloseModal(): void {
    this.newFlower = {
      name: '',
      plantType: '',
      soilType: '',
      plantingDate: '',
      tempMax: null,
      waterFrequency: '',
      location: '',
      difficulty: '',
    };
    this.selectedFile = null;
    this.imagePreviewUrl = null;
    this.selectedImageId = null;
    this.showAddModal = false;
    this.showNameSuggestions = false;
    this.filteredPlantNames = [];
    this.customPlantType = '';
    this.cdr.detectChanges();
    this.formErrors = {};
  }

  //profile editing
  startEditName(): void {
    this.draftName = this.username;
    this.editName = true;
  }

  saveName(): void {
    if (this.draftName.trim() && this.currentUser) {
      const newName = this.draftName.trim();
      const userId = this.authService.getUserId();

      if (userId) {
        const updatedUser = {
          email: this.currentUser.email,
          passwordHash: this.currentUser.passwordHash,
          username: newName,
          profilePicture: this.currentUser.profilePicture,
        };

        this.usersService.updateUser(userId as any, updatedUser).subscribe({
          next: () => {
            this.username = newName;
            this.currentUser!.username = newName;
            this.authService.overrideUsername(newName);
            this.editName = false;
            this.cdr.detectChanges();
          },
          error: (err: any) => {
            console.error('Failed to update username:', err);
            this.editName = false;
          },
        });
      }
    } else {
      this.editName = false;
    }
  }

  cancelEditName(): void {
    this.editName = false;
  }
  // nu cred ca mai trebuie daca nu schimb poza la planta
  onChangePhoto(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const reader = new FileReader();
      reader.onload = () => {
        this.profileImage = reader.result as string;
      };
      reader.readAsDataURL(input.files[0]);
    }
  }

  writeTip(): void {
    this.router.navigate(['/create-tip']);
  }
}
