import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MatMenuModule } from '@angular/material/menu';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { HeaderComponent } from '../shared/components/header/header';

interface Flower {
  name: string;
  soilType: string;
  plantType?: string;
  plantingDate: string;
  tempMax: number | null;
  waterQuantity: string;
  location: string;
  latin?: string;
  image: string;
  savedAt: string;
  water: string;
  sun: string;
  color: string;
}

interface UserTip {
  title: string;
  body: string;
  tags: string[];
  likes: number;
  date: string;
  image: string;
}

@Component({
  selector: 'app-my-account',
  standalone: true,
  imports: [CommonModule, FormsModule, MatMenuModule, MatButtonModule, MatIconModule, HeaderComponent],
  templateUrl: './my-account.html',
  styleUrls: ['./my-account.scss'],
})
export class MyAccountComponent implements OnInit {

  constructor(private route: ActivatedRoute, private router: Router) {}

  sidebarOpen = false;
  isAuthenticated = true;

  username = 'Elena Popescu';
  email = 'elena.popescu@gradina.ro';
  memberSince = 'Martie 2023';
  gardenName = 'garden name';
  profileImage = 'https://images.unsplash.com/photo-1438761681033-6461ffad8d80?w=400&q=80';

  editName = false;
  draftName = this.username;
  activeTab: 'garden' | 'tips' = 'garden';

  soilTypes = ['Clay', 'Silt', 'Peat', 'Chalk', 'Loam'];
  plantLocations = ['Indoor', 'Outdoor'];
  plantTypes = ['Succulent', 'Cactus', 'Flower', 'Vegetable', 'Herb', 'Tree', 'Shrub', 'Fern', 'Vine', 'Other'];

  flowers: Flower[] = [
    { name: 'Trandafir', soilType: 'Argilos', plantingDate: '2023-03-15', tempMax: 30, waterQuantity: 'Moderată', location: 'Grădina din spate', latin: 'Rosa', image: 'https://images.unsplash.com/photo-1586082207282-3dcb61d25ebd?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D', savedAt: '2023-03-15', water: 'Moderată', sun: 'Plin soare', color: 'Roșu' },
    { name: 'Lavandă', soilType: 'Nisipos', plantingDate: '2023-04-10', tempMax: 35, waterQuantity: 'Scăzută', location: 'Grădina din față', latin: 'Lavandula', image: 'https://images.unsplash.com/photo-1528756514091-dee5ecaa3278?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D', savedAt: '2023-04-10', water: 'Scăzută', sun: 'Plin soare', color: 'Mov' },
    { name: 'Garoafă', soilType: 'Loam', plantingDate: '2023-05-05', tempMax: 28, waterQuantity: 'Moderată', location: 'Grădina verticală', latin: 'Dianthus caryophyllus', image: 'https://images.unsplash.com/photo-1617265178200-facb3f9d8f37?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D', savedAt: '2023-05-05', water: 'Moderată', sun: 'Parțial soare', color: 'Roz' },
  ];

  tips: UserTip[] = [
    { title: 'Cum să îngrijești lavanda în sezonul rece', body: 'Lavanda este o plantă mediteraneană care rezistă bine la frig dacă este plantată în sol drenat. Toamna, tunde ușor plantele și mulcește rădăcinile pentru protecție.', tags: ['lavandă', 'iarnă', 'îngrijire'], likes: 47, date: '15 Oct 2025', image: 'https://images.unsplash.com/photo-1499578124509-1611b77778c8?w=600&q=80' },
    { title: 'Secretul unui sol bogat: compostul de acasă', body: 'Un compost bun este cheia oricărei grădini prospere. Amestecă resturi vegetale, frunze și coji de ouă — în 6-8 săptămâni vei avea cel mai bun îngrășământ natural.', tags: ['sol', 'compost', 'organic'], likes: 83, date: '28 Sep 2025', image: 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=600&q=80' },
    { title: 'Udatul corect al trandafirilor', body: 'Trandafirii urăsc apa pe frunze — aceasta favorizează ciupercile. Udă dimineața devreme direct la baza plantei și lasă apa să se infiltreze lent.', tags: ['trandafiri', 'udat', 'boli'], likes: 62, date: '10 Sep 2025', image: 'https://images.unsplash.com/photo-1490750967868-88aa4486c946?w=600&q=80' },
  ];

  showAddModal = false;
  newFlower = {
    name: '',
    plantType: '',
    soilType: '',
    plantingDate: '',
    tempMax: null as number | null,
    waterQuantity: '',
    location: '',
    image: '',
  };


  //  deschide modalul din query param
  
  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      if (params['openModal'] === 'addPlant') {
        this.showAddModal = true;
        this.router.navigate([], { relativeTo: this.route, queryParams: {}, replaceUrl: true });
      }
    });
  }


  openAddModal(): void {
    this.showAddModal = true;
  }

  closeAddModal(): void {
    this.showAddModal = false;
  }

  saveFlower(): void {
    if (!this.newFlower.name.trim()) {
      return;
    }
    this.flowers.unshift({
      name: this.newFlower.name.trim(),
      plantType: this.newFlower.plantType,
      soilType: this.newFlower.soilType,
      plantingDate: this.newFlower.plantingDate,
      tempMax: this.newFlower.tempMax,
      waterQuantity: this.newFlower.waterQuantity,
      location: this.newFlower.location,
      latin: '',
      image: this.newFlower.image || 'https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=400&q=80',
      savedAt: new Date().toLocaleDateString('en-US'),
      water: this.newFlower.waterQuantity || 'Medium',
      sun: 'Full',
      color: '#7d9169',
    });
    this.newFlower = { name: '', plantType: '', soilType: '', plantingDate: '', tempMax: null, waterQuantity: '', location: '', image: '' };
    this.showAddModal = false;
  }

  onFlowerImage(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const reader = new FileReader();
      reader.onload = () => {
        this.newFlower.image = reader.result as string;
      };
      reader.readAsDataURL(input.files[0]);
    }
  }


  // profile editing
 
  startEditName(): void {
    this.draftName = this.username;
    this.editName = true;
  }

  saveName(): void {
    if (this.draftName.trim()) {
      this.username = this.draftName.trim();
    }
    this.editName = false;
  }

  cancelEditName(): void {
    this.editName = false;
  }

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